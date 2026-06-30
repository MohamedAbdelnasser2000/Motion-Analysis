using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Core.Interfaces;

namespace SportMotionAnalysis.Core.Interfaces;

/// <summary>
/// واجهة حساب زوايا المفاصل من نقاط البوز
/// </summary>
public interface IAngleCalculator
{
    /// <summary>
    /// حساب زاوية مفصل واحد من 3 نقاط (A-B-C)
    /// B هي رأس الزاوية
    /// </summary>
    float CalculateAngle(PoseLandmark a, PoseLandmark b, PoseLandmark c);

    /// <summary>
    /// حساب جميع الزوايا العشر من قائمة 33 نقطة
    /// </summary>
    Dictionary<JointName, float> CalculateAllAngles(IList<PoseLandmark> landmarks);

    /// <summary>
    /// حساب الزاوية باستخدام إحداثيات XY فقط (2D)
    /// </summary>
    float CalculateAngle2D(float ax, float ay, float bx, float by, float cx, float cy);
}
