from fastapi import FastAPI, File, UploadFile, Form, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
from typing import Dict, Any, Optional
import uvicorn
import json

from pose_detector import PoseDetector
from angle_calculator import calculate_all_angles
from scoring_engine import scoring_engine
from session_manager import session_manager
from config import config

app = FastAPI(title="Sport Motion Analysis - AI Server")

# دعم طلبات CORS من C# (في حال تم استدعاؤه كواجهة ويب مستقبلاً)
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

detector = PoseDetector()

class SessionStartRequest(BaseModel):
    session_id: int
    reference_ranges: Optional[Dict[str, Dict[str, float]]] = None

class AnalysisResult(BaseModel):
    landmarks: list[dict]
    angles: dict[str, float]
    score: float
    frame_stats: Optional[dict] = None

@app.get("/health")
def health_check():
    """للتحقق من حالة السيرفر"""
    return {"status": "ok"}

@app.post("/session/start")
def start_session(request: SessionStartRequest):
    """بدء جلسة تتبع جديدة"""
    session_manager.start_session(request.session_id, request.reference_ranges)
    return {"status": "session_started", "session_id": request.session_id}

@app.post("/session/end/{session_id}")
def end_session(session_id: int):
    """إنهاء جلسة والحصول على الملخص"""
    summary = session_manager.end_session(session_id)
    if not summary:
        raise HTTPException(status_code=404, detail="Session not found")
    return summary

@app.post("/analyze/frame", response_model=AnalysisResult)
async def analyze_frame(
    file: UploadFile = File(...),
    session_id: Optional[int] = Form(None)
):
    """
    تحليل إطار واحد. إذا تم تمرير session_id سيتم حساب السرعة والدرجة التراكمية.
    """
    contents = await file.read()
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
        
    return AnalysisResult(
        landmarks=landmarks,
        angles=angles,
        score=score,
        frame_stats=frame_stats
    )

if __name__ == "__main__":
    uvicorn.run("main:app", host=config.host, port=config.port, reload=config.reload)
