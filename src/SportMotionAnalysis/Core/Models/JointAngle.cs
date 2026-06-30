using SportMotionAnalysis.Core.Enums;

namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// زاوية مفصل واحد في إطار واحد — يُحفظ لكل إطار
/// </summary>
public class JointAngle
{
    public int Id { get; set; }

    public int SessionId { get; set; }

    /// <summary>رقم الإطار</summary>
    public int FrameNumber { get; set; }

    /// <summary>اسم المفصل</summary>
    public JointName JointName { get; set; }

    /// <summary>الزاوية المقيسة بالدرجات</summary>
    public float Angle { get; set; }

    /// <summary>الانحراف عن النطاق المثالي (سالب=أقل، موجب=أكثر)</summary>
    public float Deviation { get; set; }

    /// <summary>سرعة تغير الزاوية بالدرجة/ثانية</summary>
    public float Velocity { get; set; }

    /// <summary>تسارع تغير الزاوية بالدرجة/ثانية²</summary>
    public float Acceleration { get; set; }

    /// <summary>الطابع الزمني بالثواني من بداية الجلسة</summary>
    public double Timestamp { get; set; }

    /// <summary>درجة الثقة في القياس (0.0-1.0) بناءً على visibility</summary>
    public float Confidence { get; set; } = 1.0f;

    // Navigation
    public virtual Session Session { get; set; } = null!;
}
