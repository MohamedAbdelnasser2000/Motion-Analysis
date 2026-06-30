using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Services;

public class CalibrationService : ICalibrationService
{
    public Calibration CalibrateLinear(
        (float x, float y) point1,
        (float x, float y) point2,
        float realDistanceCm,
        string name,
        int cameraIndex = 0)
    {
        // حساب المسافة بالبكسل
        float dx = point2.x - point1.x;
        float dy = point2.y - point1.y;
        float pixelDistance = (float)Math.Sqrt((dx * dx) + (dy * dy));

        // حساب عدد البكسلات لكل سنتيمتر
        float pixelsPerCm = pixelDistance > 0 ? pixelDistance / realDistanceCm : 1.0f;

        return new Calibration
        {
            Name = name,
            CameraIndex = cameraIndex,
            PixelsPerCm = pixelsPerCm,
            CreatedAt = DateTime.Now
        };
    }

    public Calibration CalibratePerspective(
        (float x, float y)[] imagePoints,
        (float x, float y)[] worldPoints,
        string name,
        int cameraIndex = 0)
    {
        // المعايرة المنظورية تحتاج لمكتبة مثل OpenCV لحساب مصفوفة Homography
        // هذا مجرد نموذج مبدئي (Mock) حتى دمج OpenCvSharp إذا لزم الأمر
        return new Calibration
        {
            Name = name,
            CameraIndex = cameraIndex,
            PixelsPerCm = 1.0f, // افتراضي
            CreatedAt = DateTime.Now
        };
    }

    public (float x, float y) CorrectPoint(float px, float py, Calibration calibration)
    {
        // تحويل نقطة بالبكسل إلى سنتيمتر بناءً على المعايرة الخطية
        float cmX = px / calibration.PixelsPerCm;
        float cmY = py / calibration.PixelsPerCm;
        return (cmX, cmY);
    }

    public float CalculateRealDistance(float px1, float py1, float px2, float py2, Calibration calibration)
    {
        var (cx1, cy1) = CorrectPoint(px1, py1, calibration);
        var (cx2, cy2) = CorrectPoint(px2, py2, calibration);

        double dx = cx1 - cx2;
        double dy = cy1 - cy2;
        return (float)Math.Sqrt(dx * dx + dy * dy);
    }

    public async Task<ReferenceMovement> CalibrateFromSessionAsync(int sessionId, string movementType, string notes)
    {
        // مجرد تطبيق مبدئي كعنصر نائب
        await Task.Delay(1000);
        return new ReferenceMovement
        {
            MovementName = movementType,
            Description = notes,
            CreatedAt = DateTime.UtcNow
        };
    }
}
