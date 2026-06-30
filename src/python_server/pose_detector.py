import cv2
import mediapipe as mp
import numpy as np
import logging
from config import config

logger = logging.getLogger("pose_server")

class PoseDetector:
    def __init__(self):
        # 1. تفعيل تسريع OpenCV إذا كان مدعوماً (OpenCL/GPU)
        if config.enable_gpu:
            if cv2.ocl.haveOpenCL():
                cv2.ocl.setUseOpenCL(True)
                logger.info("✅ OpenCV OpenCL (GPU/APU Acceleration) is ENABLED.")
            else:
                logger.warning("⚠️ OpenCV OpenCL is not available on this system.")

        # 2. إعداد MediaPipe
        # ملاحظة: MediaPipe Python على الويندوز يستخدم CPU افتراضياً. 
        # لتشغيل GPU حقيقي يجب توفر حزمة mediapipe-silicon أو التجميع من المصدر
        # سنستخدم model_complexity للتحكم في السرعة.
        self.mp_pose = mp.solutions.pose
        self.pose = self.mp_pose.Pose(
            model_complexity=config.model_complexity,
            smooth_landmarks=config.smooth_landmarks,
            min_detection_confidence=config.min_detection_confidence,
            min_tracking_confidence=config.min_tracking_confidence
        )
        logger.info(f"✅ PoseDetector initialized (Complexity: {config.model_complexity})")

    def process_frame(self, image_bytes: bytes):
        """
        يقوم بتحليل الصورة المستلمة كبايتات ويستخرج النقاط المفصلية (Landmarks)
        """
        # تحويل البايتات إلى مصفوفة NumPy
        nparr = np.frombuffer(image_bytes, np.uint8)
        
        # فك تشفير الصورة
        img = cv2.imdecode(nparr, cv2.IMREAD_COLOR)
        if img is None:
            return None

        # إذا كان OpenCL مفعلاً، تحويل الصورة إلى UMat لمعالجة أسرع للتحويلات اللونية
        if config.enable_gpu and cv2.ocl.useOpenCL():
            img_umat = cv2.UMat(img)
            img_rgb_umat = cv2.cvtColor(img_umat, cv2.COLOR_BGR2RGB)
            img_rgb = img_rgb_umat.get()
        else:
            img_rgb = cv2.cvtColor(img, cv2.COLOR_BGR2RGB)
        
        # ✅ [FIX] تصغير الصورة إلى 480px عرضاً قبل المعالجة لتقليل الحمل
        # هذا يُسرّع MediaPipe بشكل كبير ويقلل استهلاك RAM
        MAX_WIDTH = 480
        h, w = img_rgb.shape[:2]
        if w > MAX_WIDTH:
            scale = MAX_WIDTH / w
            img_rgb = cv2.resize(img_rgb, (MAX_WIDTH, int(h * scale)), interpolation=cv2.INTER_AREA)

        # معالجة الصورة باستخدام MediaPipe
        results = self.pose.process(img_rgb)
        
        if not results.pose_landmarks:
            return None
            
        landmarks = []
        for lm in results.pose_landmarks.landmark:
            landmarks.append({
                "x": lm.x,
                "y": lm.y,
                "z": lm.z,
                "visibility": lm.visibility
            })
            
        return landmarks
