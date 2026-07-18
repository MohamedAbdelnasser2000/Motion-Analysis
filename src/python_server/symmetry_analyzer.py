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
