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
