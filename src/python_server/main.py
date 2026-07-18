from contextlib import asynccontextmanager
from fastapi import FastAPI, File, UploadFile, Form, HTTPException, Request
from fastapi.middleware.cors import CORSMiddleware
from slowapi import Limiter, _rate_limit_exceeded_handler
from slowapi.util import get_remote_address
from slowapi.errors import RateLimitExceeded
from pydantic import BaseModel
from typing import Dict, Any, Optional
import uvicorn
import logging
import mediapipe as mp

from pose_detector import PoseDetector
from angle_calculator import calculate_all_angles
from scoring_engine import scoring_engine
from session_manager import session_manager
from config import config
import time

from kinematics_calculator import KinematicsCalculator
from center_of_mass import CenterOfMassCalculator
from phase_detector import PhaseDetector
from symmetry_analyzer import SymmetryAnalyzer

# Instances
kinematics = KinematicsCalculator()
com_calculator = CenterOfMassCalculator(total_mass_kg=70.0)
phase_detector = PhaseDetector()
symmetry_analyzer = SymmetryAnalyzer()

# ────────────────────────────────────────────────────────────
# Logging
# ────────────────────────────────────────────────────────────
logging.basicConfig(level=logging.INFO,
                    format="%(asctime)s [%(levelname)s] %(message)s")
logger = logging.getLogger("pose_server")

# ────────────────────────────────────────────────────────────
# Rate Limiting — ✅ [FIX] يمنع إغراق السيرفر بالطلبات
# ────────────────────────────────────────────────────────────
limiter = Limiter(key_func=get_remote_address)

# ────────────────────────────────────────────────────────────
# Lifespan — ✅ [FIX] Graceful Startup & Shutdown
# ────────────────────────────────────────────────────────────
detector = PoseDetector()

@asynccontextmanager
async def lifespan(app: FastAPI):
    """تهيئة الموارد عند البدء وتحريرها عند الإغلاق"""
    logger.info("✅ Sport Motion Analysis Server starting...")
    logger.info(f"   Model complexity : {config.model_complexity}")
    logger.info(f"   Host             : {config.host}:{config.port}")
    yield
    # ✅ [FIX] Graceful Shutdown — إغلاق MediaPipe بشكل نظيف
    logger.info("🛑 Shutting down — closing MediaPipe resources...")
    try:
        detector.pose.close()
        logger.info("✅ MediaPipe closed successfully.")
    except Exception as e:
        logger.warning(f"Warning during shutdown: {e}")
    # تنظيف الجلسات المنتهية
    session_manager.cleanup_old_sessions()
    logger.info("✅ Server shut down cleanly.")

# ────────────────────────────────────────────────────────────
# App
# ────────────────────────────────────────────────────────────
app = FastAPI(
    title="Sport Motion Analysis — AI Server",
    version="1.1.0",
    lifespan=lifespan
)

# ✅ تسجيل Rate Limiter
app.state.limiter = limiter
app.add_exception_handler(RateLimitExceeded, _rate_limit_exceeded_handler)

# ✅ [FIX] CORS مقيّد بـ localhost فقط (بدلاً من * )
app.add_middleware(
    CORSMiddleware,
    allow_origins=[
        "http://localhost",
        "http://127.0.0.1",
        "http://localhost:8000",
        "http://127.0.0.1:8000",
    ],
    allow_credentials=False,
    allow_methods=["GET", "POST"],
    allow_headers=["*"],
)

# ────────────────────────────────────────────────────────────
# Schemas
# ────────────────────────────────────────────────────────────
class SessionStartRequest(BaseModel):
    session_id: int
    reference_ranges: Optional[Dict[str, Dict[str, float]]] = None

class AnalysisResult(BaseModel):
    landmarks: list[dict]
    angles: dict[str, float]
    score: float
    frame_stats: Optional[dict] = None
    velocities: Optional[dict] = None
    accelerations: Optional[dict] = None
    trajectories: Optional[dict] = None
    center_of_mass: Optional[dict] = None
    phases: Optional[list] = None
    symmetry: Optional[dict] = None

# ────────────────────────────────────────────────────────────
# Endpoints
# ────────────────────────────────────────────────────────────
@app.get("/health")
def health_check():
    """للتحقق من حالة السيرفر والموارد"""
    return {
        "status": "ok",
        "active_sessions": session_manager.count_active_sessions(),
        "model_complexity": config.model_complexity,
    }

@app.get("/version")
def version():
    """إرجاع معلومات الإصدار للعميل"""
    return {
        "app_version": app.version,
        "mediapipe_version": mp.__version__,
    }

@app.post("/session/start")
def start_session(request: SessionStartRequest):
    """بدء جلسة تتبع جديدة"""
    session_manager.start_session(request.session_id, request.reference_ranges)
    logger.info(f"Session {request.session_id} started.")
    return {"status": "session_started", "session_id": request.session_id}

@app.post("/session/end/{session_id}")
def end_session(session_id: int):
    """إنهاء جلسة والحصول على الملخص"""
    summary = session_manager.end_session(session_id)
    if not summary:
        raise HTTPException(status_code=404, detail=f"Session {session_id} not found")
    logger.info(f"Session {session_id} ended. Frames: {summary.get('frame_count', 0)}")
    return summary

@app.post("/analyze/frame", response_model=AnalysisResult)
@limiter.limit("40/second")   # ✅ [FIX] حد أقصى 40 إطار/ثانية لحماية السيرفر
async def analyze_frame(
    request: Request,
    file: UploadFile = File(...),
    session_id: Optional[int] = Form(None)
):
    """
    تحليل إطار واحد. إذا تم تمرير session_id سيتم حساب السرعة والدرجة التراكمية.
    """
    if file.content_type not in ["image/jpeg", "image/png"]:
        raise HTTPException(status_code=400, detail="Invalid image format. Only JPEG and PNG are supported.")

    contents = await file.read()
    MAX_IMAGE_SIZE = 2 * 1024 * 1024  # 2 MB
    if len(contents) > MAX_IMAGE_SIZE:
        raise HTTPException(status_code=413, detail="Image size exceeds 2 MB limit.")
    landmarks = detector.process_frame(contents)

    if not landmarks:
        # إرجاع بيانات فارغة بدلاً من الخطأ لمنع تعطل واجهة C#
        return AnalysisResult(landmarks=[], angles={}, score=0.0)

    angles = calculate_all_angles(landmarks)
    score = 100.0
    frame_stats = None

    if session_id is not None:
        session = session_manager.get_session(session_id)
        if session:
            score = scoring_engine.calculate_frame_score(angles, session.reference_ranges)
            frame_stats = session.add_frame(angles, score)
    else:
        # حساب درجة لحظية بدون جلسة
        score = scoring_engine.calculate_frame_score(angles, {})

    # Calculate new metrics
    timestamp = time.time()
    kinematics_data = kinematics.update(angles, landmarks, timestamp)
    com = com_calculator.calculate(landmarks)
    phase_detector.add_frame(com, angles, timestamp)
    symmetry = symmetry_analyzer.analyze(angles)

    return AnalysisResult(
        landmarks=landmarks,
        angles=angles,
        score=score,
        frame_stats=frame_stats,
        velocities=kinematics_data['velocities'],
        accelerations=kinematics_data['accelerations'],
        trajectories=kinematics_data['trajectories'],
        center_of_mass=com,
        phases=phase_detector.detect_jump_phases(),
        symmetry=symmetry
    )

# ────────────────────────────────────────────────────────────
# Entry Point
# ────────────────────────────────────────────────────────────
if __name__ == "__main__":
    uvicorn.run(
        "main:app",
        host=config.host,
        port=config.port,
        reload=config.reload,
        log_level="info"
    )
