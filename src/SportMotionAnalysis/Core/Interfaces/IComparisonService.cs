using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Interfaces;

/// <summary>
/// واجهة مقارنة الأداء الفعلي بالنموذج المرجعي
/// </summary>
public interface IComparisonService
{
    /// <summary>
    /// مقارنة زوايا الإطار الحالي بالنموذج المرجعي
    /// يُعيد: الدرجة الإجمالية (0-100) + الانحراف لكل مفصل + التوصيات
    /// </summary>
    ComparisonResult Compare(
        Dictionary<JointName, float> actualAngles,
        ReferenceMovement reference);

    /// <summary>
    /// توليد توصية نصية بالعربية لمفصل واحد
    /// مثال: "ثني الركبة أكثر بـ 15°"
    /// </summary>
    string GenerateRecommendationAr(JointName joint, float actualAngle, float deviation);

    /// <summary>
    /// توليد توصية نصية بالإنجليزية
    /// </summary>
    string GenerateRecommendationEn(JointName joint, float actualAngle, float deviation);
}

/// <summary>
/// نتيجة المقارنة لإطار واحد
/// </summary>
public record ComparisonResult(
    float OverallScore,                             // 0-100
    Dictionary<JointName, JointComparisonDetail> JointDetails,
    List<string> RecommendationsAr,                 // توصيات بالعربية
    List<string> RecommendationsEn
);

/// <summary>
/// تفاصيل مقارنة مفصل واحد
/// </summary>
public record JointComparisonDetail(
    float ActualAngle,
    float MinIdeal,
    float MaxIdeal,
    float Deviation,                                // 0 = مثالي
    ComparisonZone Zone                             // أخضر/أصفر/أحمر
);

/// <summary>
/// منطقة اللون بناءً على الانحراف
/// </summary>
public enum ComparisonZone
{
    Green  = 0,  // ضمن النطاق المثالي
    Yellow = 1,  // انحراف ±15°
    Red    = 2   // انحراف ±30°+
}
