"""
smoke_test.py — اختبار سريع للتحقق من سلامة البيئة
يتحقق من:
1. استيراد جميع الحزم
2. تحميل MediaPipe Pose
3. اختبار FPS على صورة وهمية
"""
import sys
import time
import numpy as np

print("=" * 50)
print(" Sport Motion Analysis — Smoke Test")
print("=" * 50)
print(f"Python: {sys.version}")
print()

# 1. اختبار الاستيراد
print("[1/4] Testing imports...")
try:
    import mediapipe as mp
    import cv2
    import fastapi
    import uvicorn
    import pydantic
    print(f"  [OK] mediapipe {mp.__version__}")
    print(f"  [OK] cv2 {cv2.__version__}")
    print(f"  [OK] fastapi   {fastapi.__version__}")
    print(f"  [OK] pydantic  {pydantic.__version__}")
except ImportError as e:
    print(f"  [FAIL] Import failed: {e}")
    sys.exit(1)
print()

# 2. تحميل MediaPipe Pose
print("[2/4] Loading MediaPipe Pose model (complexity=1)...")
try:
    mp_pose = mp.solutions.pose
    mp_drawing = mp.solutions.drawing_utils
    pose = mp_pose.Pose(
        static_image_mode=False,
        model_complexity=1,
        smooth_landmarks=True,
        min_detection_confidence=0.5,
        min_tracking_confidence=0.5,
    )
    print("  ✓ MediaPipe Pose loaded (complexity=1)")
except Exception as e:
    print(f"  ✗ Failed to load Pose model: {e}")
    sys.exit(1)
print()

# 3. اختبار الأداء (FPS)
print("[3/4] FPS Benchmark (100 frames, 640x480)...")
dummy_frame = np.random.randint(0, 255, (480, 640, 3), dtype=np.uint8)

# Warm-up
for _ in range(5):
    pose.process(cv2.cvtColor(dummy_frame, cv2.COLOR_BGR2RGB))

# Benchmark
N = 100
start = time.perf_counter()
detected_count = 0
for _ in range(N):
    rgb = cv2.cvtColor(dummy_frame, cv2.COLOR_BGR2RGB)
    result = pose.process(rgb)
    if result.pose_landmarks:
        detected_count += 1
elapsed = time.perf_counter() - start

fps = N / elapsed
avg_ms = (elapsed / N) * 1000

print(f"  Frames processed: {N}")
print(f"  Total time:       {elapsed:.2f}s")
print(f"  Average FPS:      {fps:.1f}")
print(f"  Average latency:  {avg_ms:.1f}ms per frame")

if fps >= 20:
    print(f"  ✓ FPS target met! ({fps:.1f} >= 20 FPS)")
elif fps >= 15:
    print(f"  ⚠ FPS below target but acceptable ({fps:.1f} FPS)")
    print("  → Consider: model_complexity=0 or frame skip=2")
else:
    print(f"  ✗ FPS too low ({fps:.1f} FPS) — reduce model_complexity to 0")
print()

# 4. اختبار حساب الزاوية
print("[4/4] Testing angle calculation...")
try:
    def calc_angle(a, b, c):
        """حساب الزاوية بين 3 نقاط"""
        a, b, c = np.array(a), np.array(b), np.array(c)
        ba = a - b
        bc = c - b
        cos_angle = np.dot(ba, bc) / (np.linalg.norm(ba) * np.linalg.norm(bc) + 1e-8)
        cos_angle = np.clip(cos_angle, -1.0, 1.0)
        return np.degrees(np.arccos(cos_angle))

    # ركبة مثالية (90°)
    knee_angle = calc_angle([0, 1], [0, 0], [1, 0])
    assert abs(knee_angle - 90.0) < 0.01, f"Expected 90°, got {knee_angle:.2f}°"
    print(f"  ✓ Right angle test: {knee_angle:.2f}° (expected 90.0°)")

    # ساق مستقيمة (180°)
    straight_angle = calc_angle([0, 1], [0, 0], [0, -1])
    assert abs(straight_angle - 180.0) < 0.01, f"Expected 180°, got {straight_angle:.2f}°"
    print(f"  ✓ Straight leg test: {straight_angle:.2f}° (expected 180.0°)")

    print("  ✓ Angle calculations correct!")
except AssertionError as e:
    print(f"  ✗ Angle test failed: {e}")
print()

pose.close()

print("=" * 50)
if fps >= 15:
    print("✅ SMOKE TEST PASSED — Environment is ready!")
    print(f"   Achieved: {fps:.1f} FPS")
    if fps < 20:
        print("   TIP: Use model_complexity=0 to reach 20+ FPS")
else:
    print("❌ SMOKE TEST FAILED — FPS too low")
    print("   Try: model_complexity=0 or lower resolution")
print("=" * 50)
