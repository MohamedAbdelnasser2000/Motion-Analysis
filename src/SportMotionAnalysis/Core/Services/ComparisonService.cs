using System.Text.Json;
using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.Core.Models;
using Serilog;

namespace SportMotionAnalysis.Core.Services;

public class ComparisonService : IComparisonService
{
    // أوزان افتراضية تستخدم في حال لم يتم تحديدها في JSON
    private readonly Dictionary<JointName, float> _defaultJointWeights = new()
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

        // قراءة النطاقات المرجعية من JSON
        var referenceRanges = ParseAnglesJson(reference.AnglesJson);

        foreach (var joint in actualAngles.Keys)
        {
            float actual = actualAngles[joint];

            // قيم افتراضية إذا لم تكن موجودة في المرجع
            float minIdeal = 80f;
            float maxIdeal = 100f;
            float weight = _defaultJointWeights.GetValueOrDefault(joint, 1.0f);

            if (referenceRanges.TryGetValue(joint.ToString(), out var range))
            {
                minIdeal = range.Min;
                maxIdeal = range.Max;
                if (range.Weight.HasValue) weight = range.Weight.Value;
            }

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

            // حساب النتيجة الجزئية لهذا المفصل (تأثير تدريجي)
            float jointScore = Math.Max(0f, 100f - (Math.Abs(deviation) * 2f)); 
            
            totalScore += jointScore * weight;
            totalWeight += weight;
        }

        float overallScore = totalWeight > 0 ? totalScore / totalWeight : 100f;

        return new ComparisonResult(overallScore, details, recsAr, recsEn);
    }

    private Dictionary<string, ReferenceRange> ParseAnglesJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new Dictionary<string, ReferenceRange>();

        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<Dictionary<string, ReferenceRange>>(json, options) 
                   ?? new Dictionary<string, ReferenceRange>();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Failed to parse ReferenceMovement.AnglesJson. Using defaults.");
            return new Dictionary<string, ReferenceRange>();
        }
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

// نموذج مساعد للقراءة من JSON
public class ReferenceRange
{
    public float Min { get; set; }
    public float Max { get; set; }
    public float? Weight { get; set; }
}
