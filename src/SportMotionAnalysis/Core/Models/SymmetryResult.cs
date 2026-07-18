using System.Collections.Generic;

namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// نتيجة تحليل التماثل بين جانبي الجسم
/// </summary>
public class SymmetryResult
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    
    /// <summary>نسبة التماثل الكلية (0-100)</summary>
    public float OverallScore { get; set; }
    
    /// <summary>تقييم نصي (ممتاز, جيد, متوسط, الخ)</summary>
    public string Rating { get; set; } = string.Empty;
    
    /// <summary>درجات التماثل لكل مفصل (JSON)</summary>
    public string JointScoresJson { get; set; } = string.Empty;
    
    /// <summary>الاختلافات لكل مفصل (JSON)</summary>
    public string DifferencesJson { get; set; } = string.Empty;
    
    /// <summary>قائمة التحذيرات (JSON)</summary>
    public string AlertsJson { get; set; } = string.Empty;
    
    // علاقة
    public virtual Session Session { get; set; } = null!;
}
