"""
حاسبة السينماتيك الحركية
تحسب: السرعة الزاوية, التسارع الزاوي, مسار النقاط
"""
import numpy as np
from typing import List, Dict, Tuple
from collections import defaultdict

class KinematicsCalculator:
    def __init__(self):
        self.prev_angles = {}
        self.prev_velocities = {}
        self.prev_time = None
        self.trajectories = defaultdict(list)  # landmark_id -> [(x,y,z,t)]

    def update(self, angles: Dict[str, float], landmarks: List[Dict], 
               timestamp: float) -> Dict:
        """
        يستدعى كل Frame
        Returns: dict containing velocities, accelerations
        """
        dt = 0.033  # افتراض 30 FPS (1/30)
        if self.prev_time is not None:
            dt = timestamp - self.prev_time

        velocities = {}
        accelerations = {}

        # 1. حساب السرعة الزاوية
        for joint_name, current_angle in angles.items():
            prev_angle = self.prev_angles.get(joint_name, current_angle)
            velocity = (current_angle - prev_angle) / dt if dt > 0 else 0
            velocities[joint_name] = round(velocity, 2)

            # 2. حساب التسارع الزاوي
            prev_velocity = self.prev_velocities.get(joint_name, 0)
            acceleration = (velocity - prev_velocity) / dt if dt > 0 else 0
            accelerations[joint_name] = round(acceleration, 2)

        # 3. تخزين مسار النقاط
        for idx, lm in enumerate(landmarks):
            self.trajectories[idx].append({
                'x': lm['x'],
                'y': lm['y'],
                'z': lm['z'],
                'timestamp': timestamp
            })

        # تحديث الحالة
        self.prev_angles = angles.copy()
        self.prev_velocities = velocities.copy()
        self.prev_time = timestamp

        return {
            'velocities': velocities,
            'accelerations': accelerations,
            'trajectories': dict(self.trajectories)
        }

    def get_trajectory(self, landmark_id: int) -> List[Dict]:
        """يرجع مسار نقطة معينة"""
        return self.trajectories.get(landmark_id, [])

    def get_velocity_profile(self, landmark_id: int) -> List[float]:
        """سرعة نقطة معينة عبر الزمن"""
        traj = self.trajectories.get(landmark_id, [])
        velocities = []
        for i in range(1, len(traj)):
            dx = traj[i]['x'] - traj[i-1]['x']
            dy = traj[i]['y'] - traj[i-1]['y']
            dz = traj[i]['z'] - traj[i-1]['z']
            dt = traj[i]['timestamp'] - traj[i-1]['timestamp']
            if dt > 0:
                v = np.sqrt(dx**2 + dy**2 + dz**2) / dt
                velocities.append(round(v, 4))
        return velocities
