using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Services;

public class ComparisonService : IComparisonService
{
    // أوزان بسيطة للمفاصل (بعض المفاصل أهم من الأخرى في التقييم)
    private readonly Dictionary<JointName, float> _jointWeights = new()
    {
        { JointName.KneeLeft, 1.2f }, { JointName.KneeRight, 1.2f },
        { JointName.HipLeft, 1.0f }, { JointName.HipRight, 1.0f },
        { JointName.ShoulderLeft, 0.8f }, { JointName.ShoulderRight, 0.8f },
        { JointName.ElbowLeft, 0.5f }, { JointName.ElbowRight, 0.5f },
        { JointName.AnkleLeft, 1.0f }, { JointName.AnkleRight, 1.0f }
    };

    public ComparisonResult Compare(Dictionary<JointName, float> actualAngles, ReferenceMovement reference)
    {
        var details = new Dictionary<JointName, JointComparisonDetail>();
        var recsAr = new List<string>();
        var recsEn = new List<string>();

        float totalScore = 0f;
        float totalWeight = 0f;

        // سنفترض أن ReferenceMovement يحتوي على JSON لزواياه المرجعية كقاموس
        // ولكن للتبسيط سنفترض زوايا مثالية لكل حركة
        // بما أن النظام لم يحدد بنية الزوايا في ReferenceMovement، سنضع محاكاة
        
        foreach (var joint in actualAngles.Keys)
        {
            float actual = actualAngles[joint];
            // قيم افتراضية للمثال
            float minIdeal = 90f; 
            float maxIdeal = 110f; 

            float deviation = 0f;
            if (actual < minIdeal) deviation = actual - minIdeal;
            else if (actual > maxIdeal) deviation = actual - maxIdeal;

            ComparisonZone zone = ComparisonZone.Green;
            if (Math.Abs(deviation) > 30) zone = ComparisonZone.Red;
            else if (Math.Abs(deviation) > 15) zone = ComparisonZone.Yellow;

            details[joint] = new JointComparisonDetail(actual, minIdeal, maxIdeal, deviation, zone);

            if (zone != ComparisonZone.Green)
            {
                recsAr.Add(GenerateRecommendationAr(joint, actual, deviation));
                recsEn.Add(GenerateRecommendationEn(joint, actual, deviation));
            }

            // حساب النتيجة الجزئية لهذا المفصل
            float jointScore = 100f - Math.Min(Math.Abs(deviation), 100f);
            float weight = _jointWeights.GetValueOrDefault(joint, 1.0f);

            totalScore += jointScore * weight;
            totalWeight += weight;
        }

        float overallScore = totalWeight > 0 ? totalScore / totalWeight : 100f;

        return new ComparisonResult(overallScore, details, recsAr, recsEn);
    }

    public string GenerateRecommendationAr(JointName joint, float actualAngle, float deviation)
    {
        string jointNameAr = joint switch
        {
            JointName.KneeLeft => "الركبة اليسرى",
            JointName.KneeRight => "الركبة اليمنى",
            JointName.HipLeft => "الورك الأيسر",
            JointName.HipRight => "الورك الأيمن",
            JointName.ShoulderLeft => "الكتف الأيسر",
            JointName.ShoulderRight => "الكتف الأيمن",
            JointName.ElbowLeft => "الكوع الأيسر",
            JointName.ElbowRight => "الكوع الأيمن",
            JointName.AnkleLeft => "الكاحل الأيسر",
            JointName.AnkleRight => "الكاحل الأيمن",
            _ => "المفصل"
        };

        if (deviation < 0)
            return $"قم بزيادة زاوية {jointNameAr} بمقدار {Math.Abs(Math.Round(deviation, 1))} درجة.";
        else
            return $"قم بتقليل زاوية {jointNameAr} بمقدار {Math.Abs(Math.Round(deviation, 1))} درجة.";
    }

    public string GenerateRecommendationEn(JointName joint, float actualAngle, float deviation)
    {
        if (deviation < 0)
            return $"Increase the angle of {joint} by {Math.Abs(Math.Round(deviation, 1))} degrees.";
        else
            return $"Decrease the angle of {joint} by {Math.Abs(Math.Round(deviation, 1))} degrees.";
    }
}
