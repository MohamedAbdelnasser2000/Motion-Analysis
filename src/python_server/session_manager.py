import time
from typing import Dict, Any, Optional

class MotionSession:
    def __init__(self, session_id: int, reference_ranges: dict = None):
        self.session_id = session_id
        self.reference_ranges = reference_ranges or {}
        self.frame_count = 0
        self.start_time = time.time()
        self.last_frame_time = None
        self.last_angles = {}
        
        # إحصائيات مجمعة
        self.total_score = 0.0
        
    def add_frame(self, current_angles: dict, score: float) -> dict:
        """
        يضيف إطاراً ويحسب السرعة (Velocity) والتسارع (Acceleration)
        """
        current_time = time.time()
        self.frame_count += 1
        self.total_score += score
        
        frame_stats = {}
        
        # حساب السرعة إذا كان هناك إطار سابق
        dt = 0.033 # افتراض 30 FPS كاحتياط
        if self.last_frame_time:
            dt = current_time - self.last_frame_time
            if dt <= 0: dt = 0.033
            
        for joint, angle in current_angles.items():
            velocity = 0.0
            deviation = 0.0
            
            # حساب السرعة
            if joint in self.last_angles:
                velocity = (angle - self.last_angles[joint]) / dt
                
            # حساب الانحراف عن المرجع (إن وجد)
            if joint in self.reference_ranges:
                ref_min = self.reference_ranges[joint].get("min", 0)
                ref_max = self.reference_ranges[joint].get("max", 180)
                if angle < ref_min:
                    deviation = angle - ref_min
                elif angle > ref_max:
                    deviation = angle - ref_max
                    
            frame_stats[joint] = {
                "angle": angle,
                "velocity": round(velocity, 2),
                "deviation": round(deviation, 2)
            }
            
        self.last_angles = current_angles
        self.last_frame_time = current_time
        
        return frame_stats

    def get_summary(self) -> dict:
        duration = time.time() - self.start_time
        avg_fps = self.frame_count / duration if duration > 0 else 0
        avg_score = self.total_score / self.frame_count if self.frame_count > 0 else 0
        
        return {
            "session_id": self.session_id,
            "duration_seconds": round(duration, 2),
            "frame_count": self.frame_count,
            "average_fps": round(avg_fps, 1),
            "average_score": round(avg_score, 1)
        }

class SessionManager:
    def __init__(self):
        self.sessions: Dict[int, MotionSession] = {}
        
    def start_session(self, session_id: int, reference_ranges: dict = None):
        self.sessions[session_id] = MotionSession(session_id, reference_ranges)
        
    def end_session(self, session_id: int) -> Optional[dict]:
        if session_id in self.sessions:
            summary = self.sessions[session_id].get_summary()
            del self.sessions[session_id]
            return summary
        return None
        
    def get_session(self, session_id: int) -> Optional[MotionSession]:
        return self.sessions.get(session_id)

session_manager = SessionManager()
