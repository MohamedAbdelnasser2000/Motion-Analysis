namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// بيانات معايرة الكاميرا والمساحة
/// تدعم: Linear (نقطتين) + Perspective (4 نقاط) + Lens Distortion
/// </summary>
public class Calibration
{
    public int Id { get; set; }

    /// <summary>اسم المعايرة للتعريف</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>عدد البكسلات لكل سنتيمتر (Linear Calibration)</summary>
    public float PixelsPerCm { get; set; }

    /// <summary>الطول الحقيقي للجسم المرجعي بالسنتيمتر</summary>
    public float ReferenceObjectCm { get; set; }

    /// <summary>رقم الكاميرا (0, 1, 2, ...)</summary>
    public int CameraIndex { get; set; } = 0;

    /// <summary>
    /// معاملات تشويه العدسة كـ JSON
    /// Format: {"k1":0.1,"k2":0.01,"p1":0.001,"p2":0.001,"k3":0.0}
    /// </summary>
    public string? LensDistortionCoeffs { get; set; }

    /// <summary>
    /// مصفوفة الكاميرا (Camera Matrix) كـ JSON للـ Perspective Calibration
    /// </summary>
    public string? CameraMatrixJson { get; set; }

    /// <summary>
    /// Homography Matrix كـ JSON للـ Perspective Calibration (4 نقاط)
    /// </summary>
    public string? HomographyMatrixJson { get; set; }

    /// <summary>هل تستخدم Perspective Calibration؟</summary>
    public bool IsPerspective { get; set; } = false;

    /// <summary>هل تستخدم Lens Distortion Correction؟</summary>
    public bool HasLensDistortion { get; set; } = false;

    /// <summary>دقة الكاميرا عند المعايرة (عرض×ارتفاع)</summary>
    public string? ResolutionJson { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
}
