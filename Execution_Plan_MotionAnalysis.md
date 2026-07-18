# الخطة التنفيذية الشاملة
## لمشروع Motion-Analysis
### اضافة بيانات الاداء الناقصة (متوافقة مع معايير Simi Motion)

---

## فهرس المحتويات

1. [ملخص المشروع والهدف](#1-ملخص-المشروع-والهدف)
2. [تحليل الفجوات (Gap Analysis)](#2-تحليل-الفجوات-gap-analysis)
3. [العناصر الستة المطلوب اضافتها](#3-العناصر-الستة-المطلوب-اضافتها)
4. [التعديلات على Python Server](#4-التعديلات-على-python-server)
5. [التعديلات على C# Client](#5-التعديلات-على-c-client)
6. [تعديلات قاعدة البيانات (SQLite)](#6-تعديلات-قاعدة-البيانات-sqlite)
7. [التعديلات على واجهة المستخدم (UI)](#7-التعديلات-على-واجهة-المستخدم-ui)
8. [الجدول الزمني للتنفيذ](#8-الجدول-الزمني-للتنفيذ)
9. [خطة الاختبار والتأكد (Validation)](#9-خطة-الاختبار-والتأكد-validation)
10. [الملاحظات والتوصيات](#10-الملاحظات-والتوصيات)

---

## 1. ملخص المشروع والهدف

### وصف المشروع
مشروع Motion-Analysis هو نظام تحليل حركة رياضي يهدف الى تقديم تحليل بيوميكانيكي (Biomechanical Analysis) للرياضيين والطلاب في مجال التربية الرياضية. النظام يعتمد على:
- **Python FastAPI Server**: يشغل MediaPipe لاكتشاف الجسم ويحسب الزوايا والبيانات الحركية.
- **C# WinForms .NET 9**: الواجهة الرسومية التي تعرض الفيديو والرسوم والتقارير.
- **SQLite**: قاعدة البيانات لتخزين بيانات الجلسات والرياضيين.
- **HTTP JSON**: قناة الاتصال بين Python و C#.

### الهدف من هذه الخطة
اضافة **6 عناصر بيانات ناقصة** الى النظام لجعله متوافقا مع معايير انظمة التحليل الحركة الاحترافية (مثل Simi Motion). هذه العناصر هي:
1. السرعة الزاوية (Angular Velocity) - موجودة في Python لكن لا تخزن.
2. التسارع الزاوي (Angular Acceleration) - غير موجود.
3. مسار النقطة (Trajectory) - غير موجود.
4. مركز الثقل (Center of Gravity / CoM) - غير موجود.
5. مراحل الحركة (Phase Detection) - غير موجود.
6. التماثل (Symmetry Analysis) - غير موجود.

---

## 2. تحليل الفجوات (Gap Analysis)

### الوضع الحالي (Current State)
| البيان | Python | C# | DB | UI |
|--------|--------|----|----|----|
| زوايا المفاصل (2D) | موجود يحسب | موجود يعرض | موجود يخزن | موجود يعرض |
| السرعة الزاوية | موجود يحسب | لا يستقبل | لا يخزن | لا يعرض |
| التسارع الزاوي | لا يحسب | لا يستقبل | لا يخزن | لا يعرض |
| مسار النقطة | لا يحسب | لا يستقبل | لا يخزن | لا يعرض |
| مركز الثقل | لا يحسب | لا يستقبل | لا يخزن | لا يعرض |
| مراحل الحركة | لا يحسب | لا يستقبل | لا يخزن | لا يعرض |
| التماثل | لا يحسب | لا يستقبل | لا يخزن | لا يعرض |

### الوضع المستهدف (Target State)
| البيان | Python | C# | DB | UI |
|--------|--------|----|----|----|
| السرعة الزاوية | موجود يحسب | موجود يستقبل | موجود يخزن | موجود يعرض |
| التسارع الزاوي | موجود يحسب | موجود يستقبل | موجود يخزن | موجود يعرض |
| مسار النقطة | موجود يحسب | موجود يستقبل | موجود يخزن | موجود يعرض |
| مركز الثقل | موجود يحسب | موجود يستقبل | موجود يخزن | موجود يعرض |
| مراحل الحركة | موجود يحسب | موجود يستقبل | موجود يخزن | موجود يعرض |
| التماثل | موجود يحسب | موجود يستقبل | موجود يخزن | موجود يعرض |

---

## 3. العناصر الستة المطلوب اضافتها

### 3.1 السرعة الزاوية (Angular Velocity)
**التعريف:** معدل تغير الزاوية بالنسبة للزمن (درجة/ثانية).
**الصيغة:** omega = (theta2 - theta1) / delta_t
**الحالة:** موجود في Python لكن يهدر ولا يرسل الى C#.
**الحل:** اضافته الى JSON Response وتخزينه في DB.

### 3.2 التسارع الزاوي (Angular Acceleration)
**التعريف:** معدل تغير السرعة الزاوية بالنسبة للزمن (درجة/ثانية تربيع).
**الصيغة:** alpha = (omega2 - omega1) / delta_t
**الحالة:** غير موجود.
**الحل:** حسابه في Python من خلال مشتقة السرعة الزاوية.

### 3.3 مسار النقطة (Trajectory)
**التعريف:** تتبع احداثيات (X, Y, Z) لنقطة معينة على الجسم عبر الزمن.
**الحالة:** غير موجود.
**الحل:** انشاء خدمة جديدة (TrajectoryService) تخزن احداثيات كل Landmark لكل Frame.

### 3.4 مركز الثقل (Center of Gravity / CoM)
**التعريف:** النقطة التي يمكن اعتبار كتلة الجسم مركزة فيها.
**الحالة:** غير موجود.
**الحل:** حسابه باستخدام الاوزان الانثروبومترية (Anthropometric Weights) لكل جزء من الجسم.

### 3.5 مراحل الحركة (Phase Detection)
**التعريف:** تقسيم الحركة الى مراحل زمنية (اقلاع - ذروة - هبوط - استقرار).
**الحالة:** غير موجود.
**الحل:** استخدام خوارزمية كشف الذروة (Peak Detection) على بيانات الزوايا او مركز الثقل.

### 3.6 التماثل (Symmetry Analysis)
**التعريف:** مقارنة الزوايا والحركة بين الجانب الايمن والايسر من الجسم.
**الحالة:** غير موجود.
**الحل:** انشاء خدمة تقارن بين المفاصل المقابلة (Left Knee vs Right Knee).

---

## 4. التعديلات على Python Server

### 4.1 الملفات الجديدة

#### A. anthropometrics.py (جديد)
```python
"""
اوزان الاجزاء الجسمية حسب معايير Dempster (1955)
المستخدمة في حساب مركز الثقل (CoM)
"""

BODY_SEGMENT_WEIGHTS = {
    # Landmark ID: نسبة الوزن من وزن الجسم الكلي
    0: 0.081,   # Nose (جزء من الرأس)
    1: 0.081,   # Left Eye
    2: 0.081,   # Right Eye
    3: 0.081,   # Left Ear
    4: 0.081,   # Right Ear
    5: 0.028,   # Left Shoulder
    6: 0.028,   # Right Shoulder
    7: 0.022,   # Left Elbow
    8: 0.022,   # Right Elbow
    9: 0.013,   # Left Wrist
    10: 0.013,  # Right Wrist
    11: 0.100,  # Left Hip
    12: 0.100,  # Right Hip
    13: 0.046,  # Left Knee
    14: 0.046,  # Right Knee
    15: 0.014,  # Left Ankle
    16: 0.014,  # Right Ankle
    17: 0.008,  # Left Foot Index
    18: 0.008,  # Right Foot Index
    19: 0.081,  # Left Mouth (جزء من الرأس)
    20: 0.081,  # Right Mouth
    21: 0.013,  # Left Pinky
    22: 0.013,  # Right Pinky
    23: 0.013,  # Left Index
    24: 0.013,  # Right Index
    25: 0.013,  # Left Thumb
    26: 0.013,  # Right Thumb
    27: 0.014,  # Left Heel
    28: 0.014,  # Right Heel
    29: 0.008,  # Left Foot Index (مكرر)
    30: 0.008,  # Right Foot Index (مكرر)
    31: 0.008,  # Left Foot Index (مكرر)
    32: 0.008,  # Right Foot Index (مكرر)
}

# مراكز الاجزاء الجسمية (نسبة من الطول)
SEGMENT_CENTERS = {
    # Landmark ID: نسبة المسافة من البداية الى مركز الثقل
    0: 0.5, 1: 0.5, 2: 0.5, 3: 0.5, 4: 0.5,  # الرأس
    5: 0.5, 6: 0.5,  # الكتف
    7: 0.43, 8: 0.43,  # المرفق
    9: 0.39, 10: 0.39,  # المعصم
    11: 0.5, 12: 0.5,  # الورك
    13: 0.43, 14: 0.43,  # الركبة
    15: 0.39, 16: 0.39,  # الكاحل
    17: 0.5, 18: 0.5,  # القدم
}
```

#### B. kinematics_calculator.py (جديد)
```python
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
```

#### C. center_of_mass.py (جديد)
```python
"""
حاسبة مركز الثقل (Center of Mass / CoM)
"""
import numpy as np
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
```

#### D. phase_detector.py (جديد)
```python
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
```

#### E. symmetry_analyzer.py (جديد)
```python
"""
محلل التماثل (Symmetry Analysis)
يقارن بين الجانب الايمن والايسر من الجسم
"""
from typing import Dict, List, Tuple

class SymmetryAnalyzer:
    # ازواج المفاصل المقابلة
    JOINT_PAIRS = {
        'SHOULDER': ('LEFT_SHOULDER', 'RIGHT_SHOULDER'),
        'ELBOW': ('LEFT_ELBOW', 'RIGHT_ELBOW'),
        'WRIST': ('LEFT_WRIST', 'RIGHT_WRIST'),
        'HIP': ('LEFT_HIP', 'RIGHT_HIP'),
        'KNEE': ('LEFT_KNEE', 'RIGHT_KNEE'),
        'ANKLE': ('LEFT_ANKLE', 'RIGHT_ANKLE'),
    }

    def analyze(self, angles: Dict[str, float]) -> Dict:
        """
        يقارن الزوايا بين الجانبين
        returns: {
            'symmetry_scores': {'KNEE': 95.2, ...},
            'differences': {'KNEE': 5.0, ...},
            'overall': 92.5,
            'alerts': [...]
        }
        """
        symmetry_scores = {}
        differences = {}
        total_score = 0
        count = 0
        alerts = []

        for segment, (left, right) in self.JOINT_PAIRS.items():
            left_angle = angles.get(left, 0)
            right_angle = angles.get(right, 0)

            diff = abs(left_angle - right_angle)
            differences[segment] = round(diff, 2)

            # حساب نسبة التماثل: 100% = متماثل تماما
            symmetry = max(0, 100 - (diff / 180.0 * 100))
            symmetry_scores[segment] = round(symmetry, 2)

            total_score += symmetry
            count += 1

            # تحذيرات
            if symmetry < 50:
                alerts.append(f"حرج: اختلاف كبير في {segment} ({diff:.1f} درجة)")
            elif symmetry < 70:
                alerts.append(f"تحذير: اختلاف في {segment} ({diff:.1f} درجة)")

        overall = round(total_score / count, 2) if count > 0 else 0

        return {
            'symmetry_scores': symmetry_scores,
            'differences': differences,
            'overall': overall,
            'alerts': alerts,
            'rating': self._get_rating(overall)
        }

    def _get_rating(self, score: float) -> str:
        if score >= 95:
            return "ممتاز - تماثل تام"
        elif score >= 85:
            return "جيد - اختلاف بسيط"
        elif score >= 70:
            return "متوسط - يحتاج توازن"
        elif score >= 50:
            return "ضعيف - اختلاف واضح"
        else:
            return "حرج - خطر اصابة محتمل"
```

### 4.2 التعديلات على الملفات الموجودة

#### تعديل main.py (اضافة البيانات الجديدة للـ Response)
```python
# في اعلى الملف - استيراد الخدمات الجديدة
from kinematics_calculator import KinematicsCalculator
from center_of_mass import CenterOfMassCalculator
from phase_detector import PhaseDetector
from symmetry_analyzer import SymmetryAnalyzer

# انشاء instances عامة (او في SessionManager)
kinematics = KinematicsCalculator()
com_calculator = CenterOfMassCalculator(total_mass_kg=70.0)
phase_detector = PhaseDetector()
symmetry_analyzer = SymmetryAnalyzer()

# في endpoint /analyze - تعديل الـ Response
@app.post("/analyze")
def analyze_frame(data: ImageData):
    # ... الكود الحالي لاكتشاف الجسم ...

    # 1. حساب الزوايا (الموجود حاليا)
    angles = angle_calculator.calculate(landmarks)

    # 2. حساب السينماتيك (سرعة + تسارع + مسار)
    timestamp = time.time()
    kinematics_data = kinematics.update(angles, landmarks, timestamp)

    # 3. حساب مركز الثقل
    com = com_calculator.calculate(landmarks)

    # 4. اضافة للـ Phase Detector
    phase_detector.add_frame(com, angles, timestamp)

    # 5. تحليل التماثل
    symmetry = symmetry_analyzer.analyze(angles)

    # 6. تجميع الـ Response الكامل
    return {
        "landmarks": landmarks,
        "angles": angles,
        # البيانات الجديدة:
        "velocities": kinematics_data['velocities'],
        "accelerations": kinematics_data['accelerations'],
        "trajectories": kinematics_data['trajectories'],
        "center_of_mass": com,
        "phases": phase_detector.detect_jump_phases(),  # او detect_squat_phases
        "symmetry": symmetry
    }
```

---

## 5. التعديلات على C# Client

### 5.1 تعديل النماذج (Models)

#### تعديل JointAngle.cs (اضافة حقول)
```csharp
namespace MotionAnalysis.Models
{
    public class JointAngle
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        public JointName JointName { get; set; }
        public float Angle { get; set; }
        
        // الحقول الجديدة:
        public float AngularVelocity { get; set; }      // درجة/ثانية
        public float AngularAcceleration { get; set; }   // درجة/ثانية تربيع
        public float Timestamp { get; set; }             // بالثواني من بداية الجلسة
        
        // علاقة
        public Session Session { get; set; }
    }
}
```

#### انشاء TrajectoryPoint.cs (جديد)
```csharp
using System;

namespace MotionAnalysis.Models
{
    /// <summary>
    /// نقطة مسار لـ Landmark واحد في Frame واحد
    /// </summary>
    public class TrajectoryPoint
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        
        /// <summary>رقم الـ Landmark (0-32 في MediaPipe)</summary>
        public int LandmarkId { get; set; }
        
        /// <summary>الاحداثيات المكانية (Normalized 0-1)</summary>
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        
        /// <summary>الزمن بالثواني من بداية الجلسة</summary>
        public float Timestamp { get; set; }
        
        /// <summary>سرعة النقطة (وحدة/ثانية)</summary>
        public float Velocity { get; set; }
        
        // علاقة
        public Session Session { get; set; }
    }
}
```

#### انشاء MovementPhase.cs (جديد)
```csharp
namespace MotionAnalysis.Models
{
    /// <summary>
    /// مرحلة من مراحل الحركة (اقلاع, ذروة, هبوط, الخ)
    /// </summary>
    public class MovementPhase
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        
        /// <summary>اسم المرحلة بالانجليزية (takeoff, peak, landing)</summary>
        public string PhaseName { get; set; }
        
        /// <summary>اسم المرحلة بالعربية</summary>
        public string PhaseNameAr { get; set; }
        
        /// <summary>وقت البدء بالثواني</summary>
        public float StartTime { get; set; }
        
        /// <summary>وقت الانتهاء بالثواني</summary>
        public float EndTime { get; set; }
        
        /// <summary>المدة الزمنية بالثواني</summary>
        public float Duration { get; set; }
        
        /// <summary>اقصى زاوية في المرحلة (اختياري)</summary>
        public float? MaxAngle { get; set; }
        
        /// <summary>اقل زاوية في المرحلة (اختياري)</summary>
        public float? MinAngle { get; set; }
        
        /// <summary>وصف نصي للمرحلة</summary>
        public string Description { get; set; }
        
        // علاقة
        public Session Session { get; set; }
    }
}
```

#### انشاء SymmetryResult.cs (جديد)
```csharp
using System.Collections.Generic;

namespace MotionAnalysis.Models
{
    /// <summary>
    /// نتيجة تحليل التماثل بين جانبي الجسم
    /// </summary>
    public class SymmetryResult
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        
        /// <summary>نسبة التماثل الكلية (0-100)</summary>
        public float OverallScore { get; set; }
        
        /// <summary>تقييم نصي (ممتاز, جيد, متوسط, الخ)</summary>
        public string Rating { get; set; }
        
        /// <summary>درجات التماثل لكل مفصل (JSON)</summary>
        public string JointScoresJson { get; set; }
        
        /// <summary>الاختلافات لكل مفصل (JSON)</summary>
        public string DifferencesJson { get; set; }
        
        /// <summary>قائمة التحذيرات (JSON)</summary>
        public string AlertsJson { get; set; }
        
        // علاقة
        public Session Session { get; set; }
    }
}
```

#### انشاء CenterOfMassData.cs (جديد)
```csharp
namespace MotionAnalysis.Models
{
    /// <summary>
    /// بيانات مركز الثقل لكل Frame
    /// </summary>
    public class CenterOfMassData
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        
        /// <summary>كتلة الجسم بالكيلوجرام</summary>
        public float BodyMassKg { get; set; }
        
        /// <summary>الزمن بالثواني</summary>
        public float Timestamp { get; set; }
        
        // علاقة
        public Session Session { get; set; }
    }
}
```

### 5.2 تعديل DTOs (Response Models)

#### انشاء AnalysisResponse.cs (تحديث)
```csharp
using System.Collections.Generic;

namespace MotionAnalysis.Models.DTOs
{
    /// <summary>
    /// نموذج الاستجابة الكامل من Python Server
    /// </summary>
    public class AnalysisResponse
    {
        public List<LandmarkDto> Landmarks { get; set; }
        public Dictionary<string, float> Angles { get; set; }
        
        // البيانات الجديدة:
        public Dictionary<string, float> Velocities { get; set; }
        public Dictionary<string, float> Accelerations { get; set; }
        public Dictionary<int, List<TrajectoryPointDto>> Trajectories { get; set; }
        public CenterOfMassDto CenterOfMass { get; set; }
        public List<PhaseDto> Phases { get; set; }
        public SymmetryDto Symmetry { get; set; }
    }
    
    public class LandmarkDto
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        public float Visibility { get; set; }
    }
    
    public class TrajectoryPointDto
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        public float Timestamp { get; set; }
    }
    
    public class CenterOfMassDto
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        public float Mass { get; set; }
    }
    
    public class PhaseDto
    {
        public string Name { get; set; }
        public string NameAr { get; set; }
        public float StartTime { get; set; }
        public float EndTime { get; set; }
        public float Duration { get; set; }
        public string Description { get; set; }
    }
    
    public class SymmetryDto
    {
        public Dictionary<string, float> SymmetryScores { get; set; }
        public Dictionary<string, float> Differences { get; set; }
        public float Overall { get; set; }
        public List<string> Alerts { get; set; }
        public string Rating { get; set; }
    }
}
```

### 5.3 تعديل خدمات C#

#### انشاء SymmetryService.cs (جديد)
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using MotionAnalysis.Models;
using MotionAnalysis.Models.DTOs;

namespace MotionAnalysis.Services
{
    /// <summary>
    /// خدمة تحليل التماثل بين جانبي الجسم
    /// </summary>
    public class SymmetryService
    {
        private readonly Dictionary<string, (string Left, string Right)> _jointPairs = 
            new()
            {
                {"Shoulder", ("LEFT_SHOULDER", "RIGHT_SHOULDER")},
                {"Elbow", ("LEFT_ELBOW", "RIGHT_ELBOW")},
                {"Wrist", ("LEFT_WRIST", "RIGHT_WRIST")},
                {"Hip", ("LEFT_HIP", "RIGHT_HIP")},
                {"Knee", ("LEFT_KNEE", "RIGHT_KNEE")},
                {"Ankle", ("LEFT_ANKLE", "RIGHT_ANKLE")}
            };

        public SymmetryResult Analyze(SymmetryDto dto, int sessionId)
        {
            return new SymmetryResult
            {
                SessionId = sessionId,
                OverallScore = dto.Overall,
                Rating = dto.Rating,
                JointScoresJson = System.Text.Json.JsonSerializer.Serialize(dto.SymmetryScores),
                DifferencesJson = System.Text.Json.JsonSerializer.Serialize(dto.Differences),
                AlertsJson = System.Text.Json.JsonSerializer.Serialize(dto.Alerts)
            };
        }

        public string GetSymmetryColor(float score)
        {
            return score switch
            {
                >= 95 => "#4CAF50", // اخضر - ممتاز
                >= 85 => "#8BC34A", // اخضر فاتح - جيد
                >= 70 => "#FFC107", // اصفر - متوسط
                >= 50 => "#FF9800", // برتقالي - ضعيف
                _ => "#F44336"      // احمر - حرج
            };
        }
    }
}
```

#### انشاء PhaseAnalysisService.cs (جديد)
```csharp
using System.Collections.Generic;
using System.Linq;
using MotionAnalysis.Models;
using MotionAnalysis.Models.DTOs;

namespace MotionAnalysis.Services
{
    /// <summary>
    /// خدمة تحليل مراحل الحركة
    /// </summary>
    public class PhaseAnalysisService
    {
        public List<MovementPhase> ConvertFromDto(List<PhaseDto> dtos, int sessionId)
        {
            if (dtos == null) return new List<MovementPhase>();
            
            return dtos.Select(dto => new MovementPhase
            {
                SessionId = sessionId,
                PhaseName = dto.Name,
                PhaseNameAr = dto.NameAr,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Duration = dto.Duration,
                Description = dto.Description
            }).ToList();
        }

        /// <summary>
        /// يحسب اجمالي وقت الرحلة (Flight Time) للقفز
        /// </summary>
        public float CalculateFlightTime(List<MovementPhase> phases)
        {
            var takeoff = phases.FirstOrDefault(p => p.PhaseName == "takeoff");
            var landing = phases.FirstOrDefault(p => p.PhaseName == "landing");
            
            if (takeoff != null && landing != null)
            {
                return landing.EndTime - takeoff.StartTime;
            }
            return 0f;
        }
    }
}
```

---

## 6. تعديلات قاعدة البيانات (SQLite)

### 6.1 تعديل AppDbContext.cs
```csharp
public class AppDbContext : DbContext
{
    // الجداول الموجودة:
    public DbSet<User> Users { get; set; }
    public DbSet<Athlete> Athletes { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<JointAngle> JointAngles { get; set; }
    public DbSet<PoseFrame> PoseFrames { get; set; }
    public DbSet<Calibration> Calibrations { get; set; }
    public DbSet<ReferenceMovement> ReferenceMovements { get; set; }
    
    // الجداول الجديدة:
    public DbSet<TrajectoryPoint> TrajectoryPoints { get; set; }
    public DbSet<MovementPhase> MovementPhases { get; set; }
    public DbSet<SymmetryResult> SymmetryResults { get; set; }
    public DbSet<CenterOfMassData> CenterOfMassData { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ... الاعدادات الموجودة ...
        
        // اعدادات جديدة:
        
        modelBuilder.Entity<TrajectoryPoint>(entity =>
        {
            entity.HasIndex(e => new { e.SessionId, e.LandmarkId, e.Timestamp })
                  .HasDatabaseName("IX_Trajectory_Session_Landmark_Time");
            entity.HasIndex(e => e.SessionId);
        });
        
        modelBuilder.Entity<MovementPhase>(entity =>
        {
            entity.HasIndex(e => e.SessionId);
            entity.Property(e => e.PhaseName).HasMaxLength(50);
            entity.Property(e => e.PhaseNameAr).HasMaxLength(50);
        });
        
        modelBuilder.Entity<SymmetryResult>(entity =>
        {
            entity.HasIndex(e => e.SessionId).IsUnique(); // نتيجة واحدة لكل جلسة
            entity.Property(e => e.Rating).HasMaxLength(100);
        });
        
        modelBuilder.Entity<CenterOfMassData>(entity =>
        {
            entity.HasIndex(e => new { e.SessionId, e.Timestamp });
        });
        
        // تعديل JointAngle لاضافة الحقول الجديدة
        modelBuilder.Entity<JointAngle>(entity =>
        {
            entity.Property(e => e.AngularVelocity).HasDefaultValue(0f);
            entity.Property(e => e.AngularAcceleration).HasDefaultValue(0f);
            entity.HasIndex(e => new { e.SessionId, e.JointName, e.Timestamp });
        });
    }
}
```

### 6.2 Migration جديدة
```bash
# في Package Manager Console:
Add-Migration Add_MotionData_Complete -Context AppDbContext
Update-Database -Context AppDbContext
```

---


---

## 7. التعديلات على واجهة المستخدم (UI)

### 7.1 تعديل AnalysisForm.cs (اضافة عرض البيانات)

#### اضافة عناصر جديدة للـ Form:
- **DataGridView**: لعرض الجدول الزمني للزوايا + السرعة + التسارع
- **Panel**: لعرض مراحل الحركة (Takeoff -> Peak -> Landing)
- **ProgressBar**: لعرض نسبة التماثل الكلية
- **Chart (ScottPlot)**: لرسم مسار مركز الثقل (CoM Path)
- **Labels**: لعرض قيم السرعة والتسارع اللحظية

#### كود تحديث الـ UI:
```csharp
private void UpdateKinematicsDisplay(AnalysisResponse response)
{
    // 1. عرض السرعة والتسارع
    if (response.Velocities != null)
    {
        lblKneeVelocity.Text = $"سرعة الركبة: {response.Velocities.GetValueOrDefault(\"LEFT_KNEE\", 0):F2} درجة/ثانية";
        lblKneeAcceleration.Text = $"تسارع الركبة: {response.Accelerations.GetValueOrDefault(\"LEFT_KNEE\", 0):F2} درجة/ثانية تربيع";
    }

    // 2. عرض مركز الثقل
    if (response.CenterOfMass != null)
    {
        lblCoM.Text = $"مركز الثقل: X={response.CenterOfMass.X:F3}, Y={response.CenterOfMass.Y:F3}";
    }

    // 3. عرض مراحل الحركة
    if (response.Phases != null)
    {
        flowLayoutPhases.Controls.Clear();
        foreach (var phase in response.Phases)
        {
            var panel = new Panel 
            { 
                BackColor = GetPhaseColor(phase.Name),
                Size = new Size(120, 80),
                Margin = new Padding(5)
            };
            panel.Controls.Add(new Label 
            { 
                Text = phase.NameAr, 
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });
            panel.Controls.Add(new Label 
            { 
                Text = $"{phase.Duration:F2}ث", 
                Dock = DockStyle.Bottom,
                TextAlign = ContentAlignment.MiddleCenter
            });
            flowLayoutPhases.Controls.Add(panel);
        }
    }

    // 4. عرض التماثل
    if (response.Symmetry != null)
    {
        progressSymmetry.Value = Math.Min(100, (int)response.Symmetry.Overall);
        progressSymmetry.ForeColor = _symmetryService.GetSymmetryColor(response.Symmetry.Overall);
        lblSymmetryRating.Text = response.Symmetry.Rating;
        
        // عرض التحذيرات
        if (response.Symmetry.Alerts?.Any() == true)
        {
            lblSymmetryAlerts.Text = string.Join("\n", response.Symmetry.Alerts);
            lblSymmetryAlerts.ForeColor = Color.Red;
        }
    }
}

private Color GetPhaseColor(string phaseName)
{
    return phaseName.ToLower() switch
    {
        "takeoff" => Color.FromArgb(255, 193, 7),    // اصفر - اقلاع
        "flight_peak" => Color.FromArgb(76, 175, 80), // اخضر - ذروة
        "landing" => Color.FromArgb(244, 67, 54),     // احمر - هبوط
        "eccentric" => Color.FromArgb(33, 150, 243),  // ازرق - انخفاض
        "concentric" => Color.FromArgb(156, 39, 176), // بنفسجي - ارتفاع
        _ => Color.Gray
    };
}
```

### 7.2 اضافة رسم مسار النقطة (Trajectory Overlay)
```csharp
// في SkeletonRendererControl.cs
public void DrawTrajectory(Graphics g, List<TrajectoryPoint> trajectory, Color color)
{
    if (trajectory == null || trajectory.Count < 2) return;
    
    using var pen = new Pen(color, 2f) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };
    
    for (int i = 1; i < trajectory.Count; i++)
    {
        var p1 = trajectory[i - 1];
        var p2 = trajectory[i];
        
        // تحويل الاحداثيات Normalized الى بكسل
        var screenP1 = new PointF(p1.X * Width, p1.Y * Height);
        var screenP2 = new PointF(p2.X * Width, p2.Y * Height);
        
        g.DrawLine(pen, screenP1, screenP2);
    }
    
    // رسم النقاط
    foreach (var point in trajectory)
    {
        var screenPt = new PointF(point.X * Width, point.Y * Height);
        g.FillEllipse(Brushes.Yellow, screenPt.X - 3, screenPt.Y - 3, 6, 6);
    }
}
```

### 7.3 اضافة رسم مركز الثقل (CoM)
```csharp
public void DrawCenterOfMass(Graphics g, float comX, float comY, float mass)
{
    var screenX = comX * Width;
    var screenY = comY * Height;
    
    // رسم الدائرة
    float radius = 8 + (mass / 100); // حجم يتناسب مع الكتلة
    using var brush = new SolidBrush(Color.FromArgb(180, 255, 0, 0)); // احمر شفاف
    g.FillEllipse(brush, screenX - radius, screenY - radius, radius * 2, radius * 2);
    
    // رسم الصليب
    using var pen = new Pen(Color.DarkRed, 2);
    g.DrawLine(pen, screenX - radius, screenY, screenX + radius, screenY);
    g.DrawLine(pen, screenX, screenY - radius, screenX, screenY + radius);
    
    // تسمية
    g.DrawString("CoM", new Font("Arial", 8), Brushes.White, 
                 screenX + radius + 2, screenY - 8);
}
```

---

## 8. الجدول الزمني للتنفيذ

### المرحلة 1: Python Server (الاسبوع 1)

| اليوم | المهمة | الملفات | الساعات |
|-------|--------|---------|---------|
| 1 | انشاء anthropometrics.py | جديد | 2 |
| 1 | انشاء kinematics_calculator.py | جديد | 3 |
| 2 | انشاء center_of_mass.py | جديد | 2 |
| 2 | انشاء phase_detector.py | جديد | 3 |
| 3 | انشاء symmetry_analyzer.py | جديد | 2 |
| 3 | تعديل main.py (Response) | تعديل | 2 |
| 4 | اختبار Python Server | test_api.py | 4 |
| 5 | تصحيح الاخطاء وتحسين الاداء | - | 4 |

**اجمالي المرحلة 1: 22 ساعة (4-5 ايام)**

### المرحلة 2: C# Models & DB (الاسبوع 2)

| اليوم | المهمة | الملفات | الساعات |
|-------|--------|---------|---------|
| 6 | انشاء TrajectoryPoint.cs | جديد | 1 |
| 6 | انشاء MovementPhase.cs | جديد | 1 |
| 6 | انشاء SymmetryResult.cs | جديد | 1 |
| 6 | انشاء CenterOfMassData.cs | جديد | 1 |
| 7 | تعديل JointAngle.cs (اضافة حقول) | تعديل | 1 |
| 7 | تعديل DTOs (AnalysisResponse.cs) | تعديل | 2 |
| 8 | تعديل AppDbContext.cs | تعديل | 2 |
| 8 | انشاء Migration | Migration | 1 |
| 9 | انشاء SymmetryService.cs | جديد | 2 |
| 9 | انشاء PhaseAnalysisService.cs | جديد | 2 |
| 10 | اختبار الـ DB وـ Services | Tests | 4 |

**اجمالي المرحلة 2: 18 ساعة (4-5 ايام)**

### المرحلة 3: واجهة المستخدم (الاسبوع 3)

| اليوم | المهمة | الملفات | الساعات |
|-------|--------|---------|---------|
| 11 | تعديل AnalysisForm.cs (اضافة Labels) | تعديل | 3 |
| 12 | اضافة FlowLayoutPanel لمراحل الحركة | تعديل | 3 |
| 13 | اضافة ProgressBar للتماثل | تعديل | 2 |
| 13 | اضافة DataGridView للجدول الزمني | تعديل | 2 |
| 14 | تعديل SkeletonRendererControl.cs (Trajectory) | تعديل | 3 |
| 14 | اضافة رسم CoM | تعديل | 2 |
| 15 | تعديل HttpPoseDetector.cs (Parse Response) | تعديل | 2 |
| 15 | ربط البيانات بالـ UI | تعديل | 3 |
| 16 | اختبار UI وتحسين التصميم | - | 4 |

**اجمالي المرحلة 3: 24 ساعة (5-6 ايام)**

### المرحلة 4: التكامل والاختبار (الاسبوع 4)

| اليوم | المهمة | الساعات |
|-------|--------|---------|
| 17-18 | اختبار التكامل الكامل (Python <-> C# <-> DB) | 8 |
| 19 | اختبار الاداء (FPS, Memory, CPU) | 4 |
| 20 | اختبار الحالات القصوى (Edge Cases) | 4 |
| 21 | تصحيح الاخطاء النهائية | 4 |
| 22 | كتابة التوثيق والتعليقات | 4 |

**اجمالي المرحلة 4: 24 ساعة (5-6 ايام)**

---

## 9. خطة الاختبار والتأكد (Validation)

### 9.1 اختبارات Python
```python
# test_kinematics.py
import unittest
from kinematics_calculator import KinematicsCalculator

class TestKinematics(unittest.TestCase):
    def test_velocity_calculation(self):
        k = KinematicsCalculator()
        angles1 = {'knee': 90}
        angles2 = {'knee': 100}
        
        k.update(angles1, [], 0.0)
        result = k.update(angles2, [], 0.033)
        
        # 10 درجات / 0.033 ثانية تقريبا 303 درجة/ثانية
        self.assertAlmostEqual(result['velocities']['knee'], 303, delta=5)
    
    def test_acceleration_calculation(self):
        k = KinematicsCalculator()
        # Frame 1: 90 درجة
        k.update({'knee': 90}, [], 0.0)
        # Frame 2: 100 درجة (v=303)
        k.update({'knee': 100}, [], 0.033)
        # Frame 3: 120 درجة (v=606, a=303/0.033 تقريبا 9181)
        result = k.update({'knee': 120}, [], 0.066)
        
        self.assertGreater(result['accelerations']['knee'], 0)

# test_center_of_mass.py
import unittest
from center_of_mass import CenterOfMassCalculator

class TestCoM(unittest.TestCase):
    def test_com_calculation(self):
        calc = CenterOfMassCalculator(total_mass_kg=70)
        landmarks = [
            {'x': 0.5, 'y': 0.2, 'z': 0.0},  # Nose
            {'x': 0.4, 'y': 0.3, 'z': 0.0},  # Left Eye
            {'x': 0.6, 'y': 0.3, 'z': 0.0},  # Right Eye
        ]
        
        com = calc.calculate(landmarks)
        self.assertTrue(0 <= com['x'] <= 1)
        self.assertTrue(0 <= com['y'] <= 1)
        self.assertEqual(com['mass'], 70)
```

### 9.2 اختبارات C#
```csharp
// SymmetryServiceTests.cs
[TestClass]
public class SymmetryServiceTests
{
    [TestMethod]
    public void Analyze_PerfectSymmetry_Returns100()
    {
        var service = new SymmetryService();
        var dto = new SymmetryDto
        {
            SymmetryScores = new Dictionary<string, float>
            {
                {"KNEE", 100}, {"HIP", 100}, {"SHOULDER", 100}
            },
            Overall = 100,
            Rating = "ممتاز"
        };
        
        var result = service.Analyze(dto, 1);
        Assert.AreEqual(100, result.OverallScore);
        Assert.AreEqual("ممتاز", result.Rating);
    }
    
    [TestMethod]
    public void GetSymmetryColor_Excellent_ReturnsGreen()
    {
        var service = new SymmetryService();
        var color = service.GetSymmetryColor(95);
        Assert.AreEqual("#4CAF50", color);
    }
}
```

### 9.3 قائمة التأكد (Checklist)

#### Python Server:
- [ ] anthropometrics.py يحتوي على اوزان صحيحة لـ 33 نقطة
- [ ] kinematics_calculator.py يحسب السرعة والتسارع بشكل صحيح
- [ ] center_of_mass.py يعيد قيم بين 0 و 1
- [ ] phase_detector.py يكشف مراحل القفز بشكل صحيح
- [ ] symmetry_analyzer.py يعيد 100% عند التماثل التام
- [ ] main.py يرجع JSON يحتوي على جميع البيانات الجديدة
- [ ] الاختبارات تمر بنسبة 100%

#### C# Client:
- [ ] النماذج الجديدة (TrajectoryPoint, MovementPhase, SymmetryResult, CenterOfMassData) موجودة
- [ ] AppDbContext.cs يحتوي على الجداول الجديدة والفهارس
- [ ] Migration يعمل بدون اخطاء
- [ ] HttpPoseDetector.cs يستطيع قراءة جميع الحقول من JSON
- [ ] SymmetryService.cs يحول DTO الى Model بشكل صحيح
- [ ] PhaseAnalysisService.cs يحسب Flight Time بشكل صحيح

#### UI:
- [ ] السرعة والتسارع يظهران في AnalysisForm
- [ ] مراحل الحركة تظهر بألوان مختلفة
- [ ] شريط التماثل يتحدث لحظيا
- [ ] مسار النقطة يرسم على الفيديو
- [ ] مركز الثقل يظهر كدائرة حمراء
- [ ] لا يوجد Memory Leak بعد 5 دقائق تشغيل

---

## 10. الملاحظات والتوصيات

### 10.1 ملاحظات فنية
1. **الاداء**: تخزين Trajectory Points لكل Frame قد يسبب تضخم قاعدة البيانات. يفضل تخزين كل N Frame (مثلا كل 5 Frames) او تخزينها في ملف منفصل (JSON) بدلا من SQLite.
2. **الدقة**: اوزان Dempster هي تقريبات. لدقة اعلى, يمكن استخدام اوزان مخصصة حسب جنس وعمر الرياضي.
3. **الزمن**: يجب التأكد من تزامن الـ Timestamp بين Python و C# (استخدام time.time() في Python و DateTime.UtcNow في C#).

### 10.2 توصيات مستقبلية
1. **3D Analysis**: عند اضافة كاميرا ثانية, يمكن استخدام الاحداثيات Z لحساب Trajectory ثلاثي الابعاد.
2. **Force Plate**: عند اضافة لوحة قوة, يمكن ربط بيانات القوة بمراحل الحركة لحساب القوة المبذولة في كل مرحلة.
3. **Real-time Alerts**: اذا انخفضت نسبة التماثل عن 50%, يمكن اظهار تنبيه فوري للمدرب.
4. **Video Export**: يمكن اضافة Trajectory و CoM كـ Overlay على الفيديو المصدر.

### 10.3 مصادر موثوقة
- **Dempster, W.T. (1955)**: Space Requirements of the Seated Operator (لاوزان الجسم).
- **Winter, D.A. (2009)**: Biomechanics and Motor Control of Human Movement (لحسابات السينماتيك).
- **Simi Motion Documentation**: لمعايير مراحل الحركة والتماثل.

---

## ملخص التنفيذ

| العنصر | الملفات الجديدة | الملفات المعدلة | الوقت |
|--------|----------------|------------------|-------|
| السرعة الزاوية | kinematics_calculator.py | main.py, JointAngle.cs | 1 يوم |
| التسارع الزاوي | kinematics_calculator.py | main.py, JointAngle.cs | 1 يوم |
| مسار النقطة | trajectory_service.py | main.py, SkeletonRendererControl.cs | 2 يوم |
| مركز الثقل | center_of_mass.py, anthropometrics.py | main.py, AnalysisForm.cs | 2 يوم |
| مراحل الحركة | phase_detector.py | main.py, AnalysisForm.cs | 2 يوم |
| التماثل | symmetry_analyzer.py | main.py, AnalysisForm.cs | 2 يوم |
| **الاجمالي** | **6 ملفات** | **6 ملفات** | **10 ايام** |

---

**تم اعداد هذه الخطة بتاريخ: 2026-07-12**
**الاصدار: 1.0**
**المشروع: Motion-Analysis**
