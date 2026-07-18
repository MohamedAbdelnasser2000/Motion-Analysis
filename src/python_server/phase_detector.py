"""
كاشف مراحل الحركة (Phase Detection)
يستخدم لكشف مراحل: الاقلاع, الذروة, الهبوط, الاستقرار
"""
import numpy as np
from scipy.signal import find_peaks
from typing import List, Dict, Tuple

class PhaseDetector:
    def __init__(self):
        self.com_history = []  # تاريخ مركز الثقل
        self.angle_history = []  # تاريخ الزوايا

    def add_frame(self, com: Dict, angles: Dict, timestamp: float):
        """يضيف بيانات Frame لتحليلها لاحقا"""
        self.com_history.append({**com, 'timestamp': timestamp})
        self.angle_history.append({**angles, 'timestamp': timestamp})

    def detect_jump_phases(self) -> List[Dict]:
        """
        يكشف مراحل القفز بناء على مركز الثقل (Y-axis)
        في MediaPipe: Y=0 هو اعلى نقطة في الصورة
        """
        if len(self.com_history) < 10:
            return []

        y_positions = [p['y'] for p in self.com_history]
        timestamps = [p['timestamp'] for p in self.com_history]

        # ايجاد اعلى نقطة (اقل Y)
        peak_idx = np.argmin(y_positions)

        # ايجاد اقل نقطة قبل الذروة (الاقلاع)
        takeoff_candidates = y_positions[:peak_idx]
        if len(takeoff_candidates) > 0:
            takeoff_idx = np.argmax(takeoff_candidates)  # اعلى Y = اقل ارتفاع
        else:
            takeoff_idx = 0

        # ايجاد اقل نقطة بعد الذروة (الهبوط)
        landing_candidates = y_positions[peak_idx:]
        if len(landing_candidates) > 0:
            landing_idx = peak_idx + np.argmax(landing_candidates)
        else:
            landing_idx = len(y_positions) - 1

        phases = [
            {
                'name': 'takeoff',
                'name_ar': 'الاقلاع',
                'start_time': timestamps[takeoff_idx],
                'end_time': timestamps[peak_idx],
                'duration': round(timestamps[peak_idx] - timestamps[takeoff_idx], 3),
                'description': 'بداية الحركة حتى اقصى ارتفاع'
            },
            {
                'name': 'flight_peak',
                'name_ar': 'الذروة',
                'start_time': timestamps[peak_idx],
                'end_time': timestamps[peak_idx],
                'duration': 0.0,
                'description': 'اقصى ارتفاع لمركز الثقل'
            },
            {
                'name': 'landing',
                'name_ar': 'الهبوط',
                'start_time': timestamps[peak_idx],
                'end_time': timestamps[landing_idx],
                'duration': round(timestamps[landing_idx] - timestamps[peak_idx], 3),
                'description': 'الهبوط من اقصى ارتفاع حتى الاستقرار'
            }
        ]

        return phases

    def detect_squat_phases(self, knee_angle_key: str = 'LEFT_KNEE') -> List[Dict]:
        """يكشف مراحل السكوات بناء على زاوية الركبة"""
        if len(self.angle_history) < 10:
            return []

        knee_angles = [f.get(knee_angle_key, 180) for f in self.angle_history]
        timestamps = [f['timestamp'] for f in self.angle_history]

        # ايجاد اقل زاوية (اقصى انحناء)
        min_angle_idx = np.argmin(knee_angles)

        phases = [
            {
                'name': 'eccentric',
                'name_ar': 'الانخفاض',
                'start_time': timestamps[0],
                'end_time': timestamps[min_angle_idx],
                'duration': round(timestamps[min_angle_idx] - timestamps[0], 3),
                'description': 'الانخفاض حتى اقصى انحناء'
            },
            {
                'name': 'concentric',
                'name_ar': 'الارتفاع',
                'start_time': timestamps[min_angle_idx],
                'end_time': timestamps[-1],
                'duration': round(timestamps[-1] - timestamps[min_angle_idx], 3),
                'description': 'الارتفاع من اقصى انحناء'
            }
        ]

        return phases

    def clear(self):
        """مسح التاريخ لبدء جلسة جديدة"""
        self.com_history.clear()
        self.angle_history.clear()
