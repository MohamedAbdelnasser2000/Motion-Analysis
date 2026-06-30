"""
config.py — إعدادات Python FastAPI Server
"""
from dataclasses import dataclass, field
import os

@dataclass
class ServerConfig:
    # ---- Server ----
    host: str         = "127.0.0.1"
    port: int         = 8000
    workers: int      = 1
    reload: bool      = False

    # ---- MediaPipe ----
    model_complexity: int   = 0       # 0=Lite, 1=Full, 2=Heavy
    smooth_landmarks: bool  = True
    min_detection_confidence: float = 0.6
    min_tracking_confidence: float  = 0.6

    # ---- Performance ----
    max_image_size: int     = 1280    # بكسل (أقصر ضلع)
    jpeg_quality: int       = 85      # جودة الضغط
    enable_gpu: bool        = True    # تفعيل تسريع الرسوميات إن وجد

    # ---- Logging ----
    log_level: str          = "INFO"
    log_file: str           = "logs/python_server.log"

    # ---- Paths ----
    model_path: str         = ""      # فارغ = تحميل تلقائي من MediaPipe

# Singleton instance
config = ServerConfig()

# Override from environment variables (اختياري)
if os.environ.get("POSE_MODEL_COMPLEXITY"):
    config.model_complexity = int(os.environ["POSE_MODEL_COMPLEXITY"])
if os.environ.get("POSE_SERVER_PORT"):
    config.port = int(os.environ["POSE_SERVER_PORT"])
