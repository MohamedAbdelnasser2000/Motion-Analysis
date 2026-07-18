using System;
using System.Collections.Generic;
using System.Linq;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Core.Interfaces;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// خدمة تحليل التماثل بين جانبي الجسم
/// </summary>
public class SymmetryService
{
    private readonly Dictionary<string, (string Left, string Right)> _jointPairs = 
        new()
        {
            {"Shoulder", ("LEFT_SHOULDER", "RIGHT_SHOULDER")},
            {"Elbow", ("LEFT_ELBOW", "RIGHT_ELBOW")},
            {"Wrist", ("LEFT_WRIST", "RIGHT_WRIST")},
            {"Hip", ("LEFT_HIP", "RIGHT_HIP")},
            {"Knee", ("LEFT_KNEE", "RIGHT_KNEE")},
            {"Ankle", ("LEFT_ANKLE", "RIGHT_ANKLE")}
        };

    public SymmetryResult Analyze(SymmetryDto dto, int sessionId)
    {
        return new SymmetryResult
        {
            SessionId = sessionId,
            OverallScore = dto.Overall,
            Rating = dto.Rating,
            JointScoresJson = System.Text.Json.JsonSerializer.Serialize(dto.SymmetryScores),
            DifferencesJson = System.Text.Json.JsonSerializer.Serialize(dto.Differences),
            AlertsJson = System.Text.Json.JsonSerializer.Serialize(dto.Alerts)
        };
    }

    public string GetSymmetryColor(float score)
    {
        return score switch
        {
            >= 95 => "#4CAF50", // اخضر - ممتاز
            >= 85 => "#8BC34A", // اخضر فاتح - جيد
            >= 70 => "#FFC107", // اصفر - متوسط
            >= 50 => "#FF9800", // برتقالي - ضعيف
            _ => "#F44336"      // احمر - حرج
        };
    }
}
