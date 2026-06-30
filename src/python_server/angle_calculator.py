import numpy as np

def calculate_angle(a, b, c):
    """
    يحسب الزاوية بين ثلاث نقاط (2D أو 3D).
    a: النقطة الأولى
    b: النقطة المركزية (رأس الزاوية)
    c: النقطة الثالثة
    """
    a = np.array(a)
    b = np.array(b)
    c = np.array(c)
    
    # المتجهات
    ba = a - b
    bc = c - b
    
    norm_ba = np.linalg.norm(ba)
    norm_bc = np.linalg.norm(bc)
    
    if norm_ba == 0 or norm_bc == 0:
        return 0.0
        
    cosine_angle = np.dot(ba, bc) / (norm_ba * norm_bc)
    # استخدام clip لتجنب مشاكل الدقة العشرية التي قد تخرج عن النطاق [-1, 1]
    angle = np.arccos(np.clip(cosine_angle, -1.0, 1.0))
    
    return float(np.degrees(angle))

def get_point(landmarks, index):
    """
    استخراج الإحداثيات الثنائية الأبعاد (X, Y) من المعالم
    """
    lm = landmarks[index]
    return [lm['x'], lm['y']]

def calculate_all_angles(landmarks):
    """
    حساب الزوايا الرئيسية العشرة المطلوبة
    """
    if not landmarks or len(landmarks) < 33:
        return {}
        
    angles = {}
    
    # الكوع الأيسر: الكتف (11) - الكوع (13) - الرسغ (15)
    angles["LeftElbow"] = calculate_angle(get_point(landmarks, 11), get_point(landmarks, 13), get_point(landmarks, 15))
    # الكوع الأيمن: الكتف (12) - الكوع (14) - الرسغ (16)
    angles["RightElbow"] = calculate_angle(get_point(landmarks, 12), get_point(landmarks, 14), get_point(landmarks, 16))
    
    # الكتف الأيسر: الورك (23) - الكتف (11) - الكوع (13)
    angles["LeftShoulder"] = calculate_angle(get_point(landmarks, 23), get_point(landmarks, 11), get_point(landmarks, 13))
    # الكتف الأيمن: الورك (24) - الكتف (12) - الكوع (14)
    angles["RightShoulder"] = calculate_angle(get_point(landmarks, 24), get_point(landmarks, 12), get_point(landmarks, 14))
    
    # الورك الأيسر: الكتف (11) - الورك (23) - الركبة (25)
    angles["LeftHip"] = calculate_angle(get_point(landmarks, 11), get_point(landmarks, 23), get_point(landmarks, 25))
    # الورك الأيمن: الكتف (12) - الورك (24) - الركبة (26)
    angles["RightHip"] = calculate_angle(get_point(landmarks, 12), get_point(landmarks, 24), get_point(landmarks, 26))
    
    # الركبة اليسرى: الورك (23) - الركبة (25) - الكاحل (27)
    angles["LeftKnee"] = calculate_angle(get_point(landmarks, 23), get_point(landmarks, 25), get_point(landmarks, 27))
    # الركبة اليمنى: الورك (24) - الركبة (26) - الكاحل (28)
    angles["RightKnee"] = calculate_angle(get_point(landmarks, 24), get_point(landmarks, 26), get_point(landmarks, 28))
    
    # الكاحل الأيسر: الركبة (25) - الكاحل (27) - مقدمة القدم (31)
    angles["LeftAnkle"] = calculate_angle(get_point(landmarks, 25), get_point(landmarks, 27), get_point(landmarks, 31))
    # الكاحل الأيمن: الركبة (26) - الكاحل (28) - مقدمة القدم (32)
    angles["RightAnkle"] = calculate_angle(get_point(landmarks, 26), get_point(landmarks, 28), get_point(landmarks, 32))
    
    # تقريب القيم إلى منزلة عشرية واحدة
    for key in angles:
        angles[key] = round(angles[key], 1)
        
    return angles
