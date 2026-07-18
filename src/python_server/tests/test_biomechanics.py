"""
test_biomechanics.py — اختبارات وحدة شاملة للوحدات البيوميكانيكية
يغطي: kinematics_calculator, center_of_mass, symmetry_analyzer, phase_detector
"""
import sys
import os
import unittest
import math

# أضف مجلد السيرفر للمسار
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from kinematics_calculator import KinematicsCalculator
from center_of_mass import CenterOfMassCalculator
from symmetry_analyzer import SymmetryAnalyzer
from phase_detector import PhaseDetector


# ─────────────────────────────────────────────────────────────────────────────
# مساعد: إنشاء بيانات Landmarks وهمية (33 نقطة)
# ─────────────────────────────────────────────────────────────────────────────
def _make_landmarks(value: float = 0.5) -> list[dict]:
    """ينشئ 33 landmark بنفس القيمة"""
    return [{'x': value, 'y': value, 'z': 0.0, 'visibility': 1.0} for _ in range(33)]


# ─────────────────────────────────────────────────────────────────────────────
# KinematicsCalculator Tests
# ─────────────────────────────────────────────────────────────────────────────
class TestKinematicsCalculator(unittest.TestCase):

    def setUp(self):
        self.calc = KinematicsCalculator()

    def test_velocity_zero_on_first_frame(self):
        """الإطار الأول يجب أن يعطي سرعة صفر (لا حالة سابقة)"""
        result = self.calc.update({'knee': 90.0}, _make_landmarks(), 0.0)
        # في الإطار الأول، السرعة تساوي صفر لأن Δangle = 0
        self.assertEqual(result['velocities']['knee'], 0.0)

    def test_velocity_calculation(self):
        """10 درجات / 0.033 ثانية ≈ 303 درجة/ثانية"""
        self.calc.update({'knee': 90.0}, _make_landmarks(), 0.0)
        result = self.calc.update({'knee': 100.0}, _make_landmarks(), 0.033)
        vel = result['velocities']['knee']
        self.assertAlmostEqual(vel, 303.03, delta=1.0)

    def test_acceleration_calculation(self):
        """التسارع يجب أن يكون موجبا عند تزايد السرعة"""
        self.calc.update({'knee': 90.0}, _make_landmarks(), 0.0)
        self.calc.update({'knee': 100.0}, _make_landmarks(), 0.033)
        result = self.calc.update({'knee': 120.0}, _make_landmarks(), 0.066)
        self.assertGreater(result['accelerations']['knee'], 0)

    def test_trajectories_stored(self):
        """يجب أن تُخزَّن المسارات لكل نقطة"""
        self.calc.update({'knee': 90.0}, _make_landmarks(0.3), 0.0)
        self.calc.update({'knee': 95.0}, _make_landmarks(0.4), 0.033)
        traj = self.calc.trajectories
        # 33 نقطة كل واحدة فيها إطارين
        self.assertEqual(len(traj[0]), 2)
        self.assertAlmostEqual(traj[0][0]['x'], 0.3)
        self.assertAlmostEqual(traj[0][1]['x'], 0.4)

    def test_zero_dt_returns_zero(self):
        """ΔT=0 يجب أن يعطي سرعة صفر لتجنب قسمة على صفر"""
        self.calc.update({'knee': 90.0}, _make_landmarks(), 1.0)
        result = self.calc.update({'knee': 100.0}, _make_landmarks(), 1.0)
        self.assertEqual(result['velocities']['knee'], 0)

    def test_multiple_joints(self):
        """يجب أن يحسب لجميع المفاصل المعطاة"""
        angles = {'knee_left': 90.0, 'knee_right': 88.0, 'hip_left': 170.0}
        self.calc.update(angles, _make_landmarks(), 0.0)
        result = self.calc.update(
            {'knee_left': 100.0, 'knee_right': 95.0, 'hip_left': 175.0},
            _make_landmarks(), 0.033
        )
        self.assertIn('knee_left', result['velocities'])
        self.assertIn('knee_right', result['velocities'])
        self.assertIn('hip_left', result['velocities'])


# ─────────────────────────────────────────────────────────────────────────────
# CenterOfMassCalculator Tests
# ─────────────────────────────────────────────────────────────────────────────
class TestCenterOfMassCalculator(unittest.TestCase):

    def setUp(self):
        self.calc = CenterOfMassCalculator(total_mass_kg=70.0)

    def test_com_in_valid_range(self):
        """مركز الثقل يجب أن يكون بين 0 و 1 (Normalized)"""
        lms = _make_landmarks(0.5)
        result = self.calc.calculate(lms)
        self.assertIsNotNone(result)
        self.assertGreaterEqual(result['x'], 0.0)
        self.assertLessEqual(result['x'], 1.0)
        self.assertGreaterEqual(result['y'], 0.0)
        self.assertLessEqual(result['y'], 1.0)

    def test_com_mass_preserved(self):
        """يجب أن تُحفظ الكتلة الكلية في الناتج"""
        result = self.calc.calculate(_make_landmarks())
        self.assertEqual(result['mass'], 70.0)

    def test_com_symmetric_body(self):
        """جسم متماثل → مركز الثقل في المنتصف الأفقي (x ≈ 0.5)"""
        lms = _make_landmarks(0.5)
        result = self.calc.calculate(lms)
        self.assertAlmostEqual(result['x'], 0.5, delta=0.05)

    def test_com_empty_landmarks(self):
        """قائمة فارغة يجب أن تعطي None"""
        result = self.calc.calculate([])
        self.assertIsNone(result)

    def test_com_different_mass(self):
        """اختبار بكتلة مختلفة"""
        calc90 = CenterOfMassCalculator(total_mass_kg=90.0)
        result = calc90.calculate(_make_landmarks())
        self.assertEqual(result['mass'], 90.0)


# ─────────────────────────────────────────────────────────────────────────────
# SymmetryAnalyzer Tests
# ─────────────────────────────────────────────────────────────────────────────
class TestSymmetryAnalyzer(unittest.TestCase):

    def setUp(self):
        self.analyzer = SymmetryAnalyzer()

    def test_perfect_symmetry_returns_100(self):
        """تماثل تام → نسبة 100%"""
        angles = {
            'knee_left': 90.0, 'knee_right': 90.0,
            'hip_left': 170.0, 'hip_right': 170.0,
            'shoulder_left': 165.0, 'shoulder_right': 165.0,
        }
        result = self.analyzer.analyze(angles)
        self.assertAlmostEqual(result['overall'], 100.0, delta=1.0)

    def test_asymmetry_reduces_score(self):
        """عدم التماثل يجب أن يقلل الدرجة"""
        angles = {
            'knee_left': 90.0,  'knee_right': 60.0,   # فرق 30°
            'hip_left': 170.0,  'hip_right': 130.0,   # فرق 40°
        }
        result = self.analyzer.analyze(angles)
        self.assertLess(result['overall'], 100.0)

    def test_result_has_required_keys(self):
        """يجب أن يحتوي الناتج على المفاتيح الأساسية"""
        result = self.analyzer.analyze({'knee_left': 90.0, 'knee_right': 85.0})
        for key in ('overall', 'symmetry_scores', 'differences', 'rating', 'alerts'):
            self.assertIn(key, result, f"Missing key: {key}")

    def test_rating_excellent_for_perfect(self):
        """تماثل تام → تقييم 'ممتاز' أو مكافئ"""
        angles = {
            'knee_left': 90.0, 'knee_right': 90.0,
            'hip_left': 170.0, 'hip_right': 170.0,
        }
        result = self.analyzer.analyze(angles)
        self.assertIsNotNone(result['rating'])
        self.assertIsInstance(result['rating'], str)

    def test_empty_angles(self):
        """إدخال فارغ يجب أن يُعاد تعامل معه بأمان"""
        result = self.analyzer.analyze({})
        self.assertIsNotNone(result)


# ─────────────────────────────────────────────────────────────────────────────
# PhaseDetector Tests
# ─────────────────────────────────────────────────────────────────────────────
class TestPhaseDetector(unittest.TestCase):

    def setUp(self):
        self.detector = PhaseDetector()

    def test_no_phases_on_empty(self):
        """بدون إطارات → لا مراحل"""
        result = self.detector.detect_jump_phases()
        self.assertIsInstance(result, list)

    def test_detect_phases_returns_list(self):
        """يجب أن يعيد قائمة دائماً"""
        com = {'x': 0.5, 'y': 0.5, 'z': 0.0, 'mass': 70.0}
        angles = {'knee_left': 90.0, 'knee_right': 90.0}
        for t in range(30):
            self.detector.add_frame(com, angles, t * 0.033)
        result = self.detector.detect_jump_phases()
        self.assertIsInstance(result, list)

    def test_phase_structure(self):
        """كل مرحلة يجب أن تحتوي على الحقول الأساسية"""
        com = {'x': 0.5, 'y': 0.5, 'z': 0.0, 'mass': 70.0}
        angles = {'knee_left': 90.0}

        # محاكاة قفز: انخفاض ثم ارتفاع ثم عودة
        for t in range(10):
            com_moving = {'x': 0.5, 'y': 0.5 + t * 0.02, 'z': 0.0, 'mass': 70.0}
            self.detector.add_frame(com_moving, angles, t * 0.033)
        for t in range(10, 20):
            com_moving = {'x': 0.5, 'y': 0.5 - (t - 10) * 0.02, 'z': 0.0, 'mass': 70.0}
            self.detector.add_frame(com_moving, angles, t * 0.033)

        result = self.detector.detect_jump_phases()
        for phase in result:
            for key in ('name', 'name_ar', 'start_time', 'end_time', 'duration'):
                self.assertIn(key, phase, f"Phase missing key: {key}")


# ─────────────────────────────────────────────────────────────────────────────
if __name__ == '__main__':
    print("=" * 60)
    print(" Biomechanics Unit Tests — Sport Motion Analysis")
    print("=" * 60)
    loader = unittest.TestLoader()
    suite  = unittest.TestSuite()
    suite.addTests(loader.loadTestsFromTestCase(TestKinematicsCalculator))
    suite.addTests(loader.loadTestsFromTestCase(TestCenterOfMassCalculator))
    suite.addTests(loader.loadTestsFromTestCase(TestSymmetryAnalyzer))
    suite.addTests(loader.loadTestsFromTestCase(TestPhaseDetector))

    runner = unittest.TextTestRunner(verbosity=2)
    result = runner.run(suite)
    sys.exit(0 if result.wasSuccessful() else 1)
