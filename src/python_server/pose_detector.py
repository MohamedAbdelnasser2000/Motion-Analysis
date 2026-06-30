import cv2
import mediapipe as mp
import numpy as np
from config import config

class PoseDetector:
    def __init__(self):
        self.mp_pose = mp.solutions.pose
        self.pose = self.mp_pose.Pose(
            model_complexity=config.model_complexity,
            smooth_landmarks=config.smooth_landmarks,
            min_detection_confidence=config.min_detection_confidence,
            min_tracking_confidence=config.min_tracking_confidence
        )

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
        
        # تحويل الألوان من BGR (الافتراضي في OpenCV) إلى RGB (المدعوم في MediaPipe)
        img_rgb = cv2.cvtColor(img, cv2.COLOR_BGR2RGB)
        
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
