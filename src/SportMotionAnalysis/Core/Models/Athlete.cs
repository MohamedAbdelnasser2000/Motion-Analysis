namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// بيانات الرياضي / الطالب المحلل
/// </summary>
public class Athlete
{
    public int Id { get; set; }

    /// <summary>المستخدم المالك (Professor/Admin أضافه)</summary>
    public int UserId { get; set; }

    /// <summary>الاسم الكامل</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>العمر بالسنوات</summary>
    public int? Age { get; set; }

    /// <summary>الجنس (M/F)</summary>
    public string? Gender { get; set; }

    /// <summary>الوزن بالكيلوغرام</summary>
    public float? Weight { get; set; }

    /// <summary>الطول بالسنتيمتر</summary>
    public float? Height { get; set; }

    /// <summary>الرياضة التخصصية</summary>
    public string? Sport { get; set; }

    /// <summary>مسار صورة الرياضي</summary>
    public string? PhotoPath { get; set; }

    /// <summary>ملاحظات إضافية</summary>
    public string? Notes { get; set; }

    /// <summary>هل محذوف منطقياً (Soft Delete)</summary>
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual User User { get; set; } = null!;
    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
}
