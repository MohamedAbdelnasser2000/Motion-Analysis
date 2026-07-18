using SportMotionAnalysis.Core.Enums;

namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// جلسة تحليل حركية واحدة (Live Camera أو Video File)
/// </summary>
public class Session
{
    public int Id { get; set; }

    public int AthleteId { get; set; }

    /// <summary>نوع الحركة المحللة</summary>
    public MovementType MovementType { get; set; } = MovementType.General;

    /// <summary>وقت بدء التسجيل</summary>
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    /// <summary>مسار ملف الفيديو (null إذا كانت Live Camera)</summary>
    public string? VideoPath { get; set; }

    /// <summary>ملاحظات المحلل</summary>
    public string? Notes { get; set; }

    /// <summary>معرف المعايرة المستخدمة</summary>
    public int? CalibrationId { get; set; }

    /// <summary>درجة الأداء الإجمالية (0-100)</summary>
    public float? Score { get; set; }

    /// <summary>المستخدم الذي أجرى التحليل</summary>
    public int CreatedBy { get; set; }

    /// <summary>مدة الجلسة بالثواني</summary>
    public double? DurationSeconds { get; set; }

    /// <summary>إجمالي الإطارات المحللة</summary>
    public int? TotalFrames { get; set; }

    /// <summary>متوسط FPS أثناء الجلسة</summary>
    public float? AverageFps { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual Athlete Athlete { get; set; } = null!;
    public virtual Calibration? Calibration { get; set; }
    public virtual User Creator { get; set; } = null!;
    public virtual ICollection<PoseFrame> PoseFrames { get; set; } = new List<PoseFrame>();
    public virtual ICollection<JointAngle> JointAngles { get; set; } = new List<JointAngle>();
    public virtual ICollection<MovementPhase> MovementPhases { get; set; } = new List<MovementPhase>();
    public virtual SymmetryResult? SymmetryResult { get; set; }
    public virtual ICollection<CenterOfMassData> CenterOfMassData { get; set; } = new List<CenterOfMassData>();
}
