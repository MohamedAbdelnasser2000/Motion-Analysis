class ScoringEngine:
    """
    يحسب درجة الأداء (0-100) بناءً على مدى تطابق الزوايا الفعلية مع النطاقات المرجعية المثالية.
    """
    
    def __init__(self):
        # الأوزان الافتراضية للمفاصل (يمكن تخصيصها لاحقاً حسب الحركة)
        self.joint_weights = {
            "LeftKnee": 1.0, "RightKnee": 1.0,
            "LeftHip": 1.0, "RightHip": 1.0,
            "LeftShoulder": 0.8, "RightShoulder": 0.8,
            "LeftElbow": 0.6, "RightElbow": 0.6,
            "LeftAnkle": 0.8, "RightAnkle": 0.8
        }

    def calculate_frame_score(self, current_angles: dict[str, float], reference_ranges: dict[str, dict[str, float]]) -> float:
        """
        يحسب درجة الإطار الحالي.
        reference_ranges: {"LeftKnee": {"min": 90, "max": 110}, ...}
        """
        if not current_angles or not reference_ranges:
            return 100.0 # إذا لم يكن هناك مرجع، الدرجة الافتراضية 100
            
        total_weight = 0
        earned_score = 0
        
        for joint, angle in current_angles.items():
            # إذا كان المفصل له مرجع
            if joint in reference_ranges:
                weight = self.joint_weights.get(joint, 1.0)
                total_weight += weight
                
                ref_min = reference_ranges[joint].get("min", 0)
                ref_max = reference_ranges[joint].get("max", 180)
                
                # إذا كانت الزاوية ضمن النطاق المثالي، يأخذ الدرجة الكاملة
                if ref_min <= angle <= ref_max:
                    earned_score += 100 * weight
                else:
                    # حساب الانحراف
                    deviation = min(abs(angle - ref_min), abs(angle - ref_max))
                    
                    # خصم 2 نقطة لكل درجة انحراف
                    penalty = deviation * 2.0
                    joint_score = max(0, 100 - penalty)
                    
                    earned_score += joint_score * weight
        
        if total_weight == 0:
            return 100.0
            
        final_score = earned_score / total_weight
        return round(final_score, 1)

scoring_engine = ScoringEngine()
