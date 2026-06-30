using SportMotionAnalysis.Core.Enums;

namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// نموذج حركة مرجعي للمقارنة (مدمج أو مخصص من الأستاذ)
/// </summary>
public class ReferenceMovement
{
    public int Id { get; set; }

    /// <summary>اسم الحركة بالعربية</summary>
    public string MovementName { get; set; } = string.Empty;

    /// <summary>نوع الرياضة</summary>
    public string SportType { get; set; } = string.Empty;

    /// <summary>وصف تفصيلي للحركة</summary>
    public string? Description { get; set; }

    /// <summary>
    /// النطاقات المثالية لكل مفصل كـ JSON
    /// Format: {"knee_left":{"min":130,"max":160,"weight":0.15}, ...}
    /// </summary>
    public string AnglesJson { get; set; } = "{}";

    /// <summary>هل هو نموذج مخصص (من أستاذ) أم مدمج؟</summary>
    public bool IsCustom { get; set; } = false;

    /// <summary>المستخدم الذي أنشأ النموذج (null للمدمج)</summary>
    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual User? Creator { get; set; }
}
