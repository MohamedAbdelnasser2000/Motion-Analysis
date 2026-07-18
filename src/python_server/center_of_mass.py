"""
حاسبة مركز الثقل (Center of Mass / CoM)
"""
import numpy as np
from typing import List, Dict
from anthropometrics import BODY_SEGMENT_WEIGHTS, SEGMENT_CENTERS

class CenterOfMassCalculator:
    def __init__(self, total_mass_kg: float = 70.0):
        self.total_mass = total_mass_kg

    def calculate(self, landmarks: List[Dict]) -> Dict[str, float]:
        """
        landmarks: قائمة بـ 33 نقطة من MediaPipe
        returns: {'x': float, 'y': float, 'z': float, 'mass': float}
        """
        weighted_x = weighted_y = weighted_z = 0.0
        total_weight = 0.0

        for idx, lm in enumerate(landmarks):
            weight = BODY_SEGMENT_WEIGHTS.get(idx, 0.0)
            if weight > 0:
                weighted_x += lm['x'] * weight
                weighted_y += lm['y'] * weight
                weighted_z += lm['z'] * weight
                total_weight += weight

        if total_weight == 0:
            return {'x': 0.0, 'y': 0.0, 'z': 0.0, 'mass': self.total_mass}

        return {
            'x': round(weighted_x / total_weight, 4),
            'y': round(weighted_y / total_weight, 4),
            'z': round(weighted_z / total_weight, 4),
            'mass': self.total_mass
        }

    def calculate_segment_com(self, landmark1: Dict, landmark2: Dict, 
                              segment_id: int) -> Dict[str, float]:
        """حساب مركز ثقل جزء واحد (مثلا: الفخذ)"""
        ratio = SEGMENT_CENTERS.get(segment_id, 0.5)
        return {
            'x': landmark1['x'] + (landmark2['x'] - landmark1['x']) * ratio,
            'y': landmark1['y'] + (landmark2['y'] - landmark1['y']) * ratio,
            'z': landmark1['z'] + (landmark2['z'] - landmark1['z']) * ratio
        }
