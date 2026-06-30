using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Interfaces;

/// <summary>
/// واجهة خدمة المعايرة (Linear + Perspective + Lens Distortion)
/// </summary>
public interface ICalibrationService
{
    /// <summary>
    /// معايرة خطية بسيطة: نقطتان + بعد حقيقي → PixelsPerCm
    /// </summary>
    Calibration CalibrateLinear(
        (float x, float y) point1,
        (float x, float y) point2,
        float realDistanceCm,
        string name,
        int cameraIndex = 0);

    /// <summary>
    /// معايرة منظورية: 4 نقاط → Homography Matrix
    /// </summary>
    Calibration CalibratePerspective(
        (float x, float y)[] imagePoints,
        (float x, float y)[] worldPoints,
        string name,
        int cameraIndex = 0);

    /// <summary>
    /// تصحيح إحداثيات نقطة بناءً على المعايرة
    /// يُحول البكسل → سنتيمتر
    /// </summary>
    (float x, float y) CorrectPoint(float px, float py, Calibration calibration);

    /// <summary>
    /// حساب المسافة الحقيقية بالسنتيمتر بين نقطتين
    /// </summary>
    float CalculateRealDistance(float px1, float py1, float px2, float py2, Calibration calibration);

    /// <summary>
    /// استخراج بيانات مرجعية من جلسة مسجلة
    /// </summary>
    Task<ReferenceMovement> CalibrateFromSessionAsync(int sessionId, string movementType, string notes);
}
