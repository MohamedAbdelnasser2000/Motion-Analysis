import time
import logging
from typing import Dict, Optional

logger = logging.getLogger("pose_server")

# ✅ [FIX] Session TTL — الجلسات تُحذف تلقائياً بعد ساعة إذا لم تُغلق
MAX_SESSION_AGE_SECONDS = 3600      # ساعة واحدة
MAX_ACTIVE_SESSIONS     = 50        # حد أقصى للجلسات المتزامنة


class MotionSession:
    def __init__(self, session_id: int, reference_ranges: dict = None):
        self.session_id      = session_id
        self.reference_ranges = reference_ranges or {}
        self.frame_count     = 0
        self.start_time      = time.time()
        self.last_frame_time: Optional[float] = None
        self.last_active_time = time.time()   # ✅ يُحدَّث مع كل إطار لـ TTL
        self.last_angles: dict = {}

        # إحصائيات مجمعة
        self.total_score = 0.0

    def add_frame(self, current_angles: dict, score: float) -> dict:
        """
        يضيف إطاراً ويحسب السرعة (Velocity) والانحراف (Deviation).
        """
        current_time = time.time()
        self.frame_count     += 1
        self.total_score     += score
        self.last_active_time = current_time   # ✅ تحديث وقت آخر نشاط

        frame_stats: dict = {}

        # حساب dt (الفاصل الزمني بين الإطارات)
        dt = 0.033  # افتراض 30 FPS كاحتياط
        if self.last_frame_time:
            dt = current_time - self.last_frame_time
            if dt <= 0:
                dt = 0.033

        for joint, angle in current_angles.items():
            velocity  = 0.0
            deviation = 0.0

            # حساب السرعة الزاوية (درجة/ثانية)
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
                "angle"    : round(angle,    2),
                "velocity" : round(velocity, 2),
                "deviation": round(deviation,2)
            }

        self.last_angles     = current_angles
        self.last_frame_time = current_time

        return frame_stats

    def get_summary(self) -> dict:
        duration  = time.time() - self.start_time
        avg_fps   = self.frame_count / duration   if duration   > 0 else 0
        avg_score = self.total_score / self.frame_count if self.frame_count > 0 else 0

        return {
            "session_id"      : self.session_id,
            "duration_seconds": round(duration,  2),
            "frame_count"     : self.frame_count,
            "average_fps"     : round(avg_fps,   1),
            "average_score"   : round(avg_score, 1),
        }

    @property
    def is_expired(self) -> bool:
        """✅ True إذا تجاوزت الجلسة TTL المحدد"""
        return (time.time() - self.last_active_time) > MAX_SESSION_AGE_SECONDS


class SessionManager:
    def __init__(self):
        self._sessions: Dict[int, MotionSession] = {}

    def start_session(self, session_id: int, reference_ranges: dict = None):
        # ✅ تنظيف الجلسات المنتهية قبل إضافة جلسة جديدة
        self.cleanup_old_sessions()

        if len(self._sessions) >= MAX_ACTIVE_SESSIONS:
            # حذف الجلسة الأقدم إذا وصلنا للحد الأقصى
            oldest_id = min(self._sessions, key=lambda sid: self._sessions[sid].start_time)
            logger.warning(f"Max sessions reached. Evicting oldest session {oldest_id}.")
            del self._sessions[oldest_id]

        self._sessions[session_id] = MotionSession(session_id, reference_ranges)
        logger.info(f"Session {session_id} started. Active: {len(self._sessions)}")

    def end_session(self, session_id: int) -> Optional[dict]:
        if session_id in self._sessions:
            summary = self._sessions[session_id].get_summary()
            del self._sessions[session_id]
            logger.info(f"Session {session_id} ended. Remaining: {len(self._sessions)}")
            return summary
        return None

    def get_session(self, session_id: int) -> Optional[MotionSession]:
        return self._sessions.get(session_id)

    def count_active_sessions(self) -> int:
        return len(self._sessions)

    def cleanup_old_sessions(self) -> int:
        """✅ [FIX] حذف الجلسات المنتهية (TTL) لمنع Memory Leak"""
        expired_ids = [sid for sid, s in self._sessions.items() if s.is_expired]
        for sid in expired_ids:
            logger.warning(f"Evicting expired session {sid} (no activity for {MAX_SESSION_AGE_SECONDS}s).")
            del self._sessions[sid]
        return len(expired_ids)


session_manager = SessionManager()
