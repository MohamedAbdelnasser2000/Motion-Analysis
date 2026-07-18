using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Core.Services;

namespace SportMotionAnalysis.Tests;

/// <summary>
/// اختبارات وحدة لـ SymmetryService و PhaseAnalysisService
/// §9.2 من خطة التنفيذ
/// </summary>

// ─────────────────────────────────────────────────────────────────────────────
// SymmetryService Tests
// ─────────────────────────────────────────────────────────────────────────────
public class SymmetryServiceTests
{
    private readonly SymmetryService _service = new();

    [Fact]
    public void Analyze_PerfectSymmetry_Returns100Score()
    {
        // Arrange
        var dto = new SymmetryDto(
            SymmetryScores: new Dictionary<string, float>
            {
                {"Knee", 100f}, {"Hip", 100f}, {"Shoulder", 100f}
            },
            Differences: new Dictionary<string, float>
            {
                {"Knee", 0f}, {"Hip", 0f}, {"Shoulder", 0f}
            },
            Overall: 100f,
            Alerts: new List<string>(),
            Rating: "ممتاز"
        );

        // Act
        var result = _service.Analyze(dto, sessionId: 1);

        // Assert
        Assert.Equal(1, result.SessionId);
        Assert.Equal(100f, result.OverallScore);
        Assert.Equal("ممتاز", result.Rating);
    }

    [Fact]
    public void Analyze_PoorSymmetry_LowScore()
    {
        // Arrange
        var dto = new SymmetryDto(
            SymmetryScores: new Dictionary<string, float>
            {
                {"Knee", 40f}, {"Hip", 35f}
            },
            Differences: new Dictionary<string, float>
            {
                {"Knee", 30f}, {"Hip", 40f}
            },
            Overall: 37.5f,
            Alerts: new List<string> { "تفاوت كبير في الركبة", "تفاوت كبير في الورك" },
            Rating: "ضعيف"
        );

        // Act
        var result = _service.Analyze(dto, sessionId: 2);

        // Assert
        Assert.Equal(37.5f, result.OverallScore);
        Assert.Equal("ضعيف", result.Rating);
        Assert.NotEmpty(result.AlertsJson);
    }

    [Fact]
    public void Analyze_SetsSessionId_Correctly()
    {
        var dto = new SymmetryDto(new Dictionary<string, float>(),
            new Dictionary<string, float>(), 80f, new List<string>(), "جيد");
        var result = _service.Analyze(dto, sessionId: 42);
        Assert.Equal(42, result.SessionId);
    }

    [Fact]
    public void GetSymmetryColor_Excellent_ReturnsGreen()
    {
        var color = _service.GetSymmetryColor(97f);
        Assert.Equal("#4CAF50", color);
    }

    [Fact]
    public void GetSymmetryColor_Good_ReturnsLightGreen()
    {
        var color = _service.GetSymmetryColor(88f);
        Assert.Equal("#8BC34A", color);
    }

    [Fact]
    public void GetSymmetryColor_Average_ReturnsYellow()
    {
        var color = _service.GetSymmetryColor(75f);
        Assert.Equal("#FFC107", color);
    }

    [Fact]
    public void GetSymmetryColor_Poor_ReturnsOrange()
    {
        var color = _service.GetSymmetryColor(55f);
        Assert.Equal("#FF9800", color);
    }

    [Fact]
    public void GetSymmetryColor_Critical_ReturnsRed()
    {
        var color = _service.GetSymmetryColor(30f);
        Assert.Equal("#F44336", color);
    }

    [Fact]
    public void Analyze_SerializesJsonFields()
    {
        var scores = new Dictionary<string, float> { {"Knee", 95f} };
        var diffs  = new Dictionary<string, float> { {"Knee", 3f} };
        var alerts = new List<string> { "تحذير" };
        var dto    = new SymmetryDto(scores, diffs, 95f, alerts, "ممتاز");

        var result = _service.Analyze(dto, 1);

        Assert.Contains("Knee", result.JointScoresJson);
        Assert.Contains("95", result.JointScoresJson);
        Assert.Contains("تحذير", result.AlertsJson);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// PhaseAnalysisService Tests
// ─────────────────────────────────────────────────────────────────────────────
public class PhaseAnalysisServiceTests
{
    private readonly PhaseAnalysisService _service = new();

    [Fact]
    public void ConvertFromDto_NullInput_ReturnsEmptyList()
    {
        var result = _service.ConvertFromDto(null!, sessionId: 1);
        Assert.Empty(result);
    }

    [Fact]
    public void ConvertFromDto_EmptyList_ReturnsEmptyList()
    {
        var result = _service.ConvertFromDto(new List<PhaseDto>(), sessionId: 1);
        Assert.Empty(result);
    }

    [Fact]
    public void ConvertFromDto_ValidDtos_MapsCorrectly()
    {
        // Arrange
        var dtos = new List<PhaseDto>
        {
            new PhaseDto("takeoff", "الاقلاع", 0.0f, 0.3f, 0.3f, "مرحلة الاقلاع"),
            new PhaseDto("flight_peak", "الذروة", 0.3f, 0.6f, 0.3f, "ذروة القفز"),
            new PhaseDto("landing", "الهبوط", 0.6f, 1.0f, 0.4f, "مرحلة الهبوط"),
        };

        // Act
        var result = _service.ConvertFromDto(dtos, sessionId: 5);

        // Assert
        Assert.Equal(3, result.Count);
        Assert.All(result, p => Assert.Equal(5, p.SessionId));

        var takeoff = result[0];
        Assert.Equal("takeoff", takeoff.PhaseName);
        Assert.Equal("الاقلاع", takeoff.PhaseNameAr);
        Assert.Equal(0.0f, takeoff.StartTime);
        Assert.Equal(0.3f, takeoff.EndTime);
        Assert.Equal(0.3f, takeoff.Duration);
    }

    [Fact]
    public void CalculateFlightTime_WithTakeoffAndLanding_ReturnsCorrectTime()
    {
        // Arrange
        var phases = new List<MovementPhase>
        {
            new MovementPhase { PhaseName = "takeoff",  StartTime = 0.5f, EndTime = 0.8f, Duration = 0.3f, SessionId = 1 },
            new MovementPhase { PhaseName = "landing",  StartTime = 1.2f, EndTime = 1.5f, Duration = 0.3f, SessionId = 1 },
        };

        // Act
        float flightTime = _service.CalculateFlightTime(phases);

        // Assert — landing.EndTime - takeoff.StartTime = 1.5 - 0.5 = 1.0
        Assert.Equal(1.0f, flightTime, precision: 3);
    }

    [Fact]
    public void CalculateFlightTime_MissingTakeoff_ReturnsZero()
    {
        var phases = new List<MovementPhase>
        {
            new MovementPhase { PhaseName = "landing", StartTime = 1.0f, EndTime = 1.3f, SessionId = 1 }
        };
        Assert.Equal(0f, _service.CalculateFlightTime(phases));
    }

    [Fact]
    public void CalculateFlightTime_MissingLanding_ReturnsZero()
    {
        var phases = new List<MovementPhase>
        {
            new MovementPhase { PhaseName = "takeoff", StartTime = 0.5f, EndTime = 0.8f, SessionId = 1 }
        };
        Assert.Equal(0f, _service.CalculateFlightTime(phases));
    }

    [Fact]
    public void CalculateFlightTime_EmptyList_ReturnsZero()
    {
        Assert.Equal(0f, _service.CalculateFlightTime(new List<MovementPhase>()));
    }

    [Fact]
    public void ConvertFromDto_SinglePhase_SetsAllFields()
    {
        var dtos = new List<PhaseDto>
        {
            new PhaseDto("eccentric", "الانخفاض", 0.0f, 0.5f, 0.5f, "مرحلة الانخفاض")
        };
        var result = _service.ConvertFromDto(dtos, sessionId: 7);
        var phase = result[0];
        Assert.Equal(7, phase.SessionId);
        Assert.Equal("eccentric", phase.PhaseName);
        Assert.Equal("الانخفاض", phase.PhaseNameAr);
        Assert.Equal(0.0f, phase.StartTime);
        Assert.Equal(0.5f, phase.EndTime);
        Assert.Equal(0.5f, phase.Duration);
        Assert.Equal("مرحلة الانخفاض", phase.Description);
    }
}
