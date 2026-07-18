namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// مرحلة من مراحل الحركة (اقلاع, ذروة, هبوط, الخ)
/// </summary>
public class MovementPhase
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    
    /// <summary>اسم المرحلة بالانجليزية (takeoff, peak, landing)</summary>
    public string PhaseName { get; set; } = string.Empty;
    
    /// <summary>اسم المرحلة بالعربية</summary>
    public string PhaseNameAr { get; set; } = string.Empty;
    
    /// <summary>وقت البدء بالثواني</summary>
    public float StartTime { get; set; }
    
    /// <summary>وقت الانتهاء بالثواني</summary>
    public float EndTime { get; set; }
    
    /// <summary>المدة الزمنية بالثواني</summary>
    public float Duration { get; set; }
    
    /// <summary>اقصى زاوية في المرحلة (اختياري)</summary>
    public float? MaxAngle { get; set; }
    
    /// <summary>اقل زاوية في المرحلة (اختياري)</summary>
    public float? MinAngle { get; set; }
    
    /// <summary>وصف نصي للمرحلة</summary>
    public string Description { get; set; } = string.Empty;
    
    // علاقة
    public virtual Session Session { get; set; } = null!;
}
