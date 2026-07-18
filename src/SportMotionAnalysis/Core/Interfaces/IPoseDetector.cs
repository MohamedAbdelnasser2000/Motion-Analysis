using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Interfaces;

/// <summary>
/// واجهة محرك كشف البوز (MediaPipe عبر FastAPI)
/// </summary>
public interface IPoseDetector : IDisposable
{
    /// <summary>هل Python Server متصل وجاهز؟</summary>
    bool IsConnected { get; }

    /// <summary>
    /// تحليل إطار واحد — يرسله لـ FastAPI ويستقبل 33 نقطة + 10 زوايا
    /// </summary>
    /// <param name="frameBytes">بيانات الصورة (JPEG أو PNG)</param>
    /// <param name="sessionId">رقم الجلسة الاختياري לחساب السرعة والدرجات</param>
    /// <returns>نتيجة التحليل أو null عند الفشل</returns>
    Task<PoseResult?> AnalyzeFrameAsync(byte[] frameBytes, int? sessionId = null, CancellationToken ct = default);

    /// <summary>بدء جلسة جديدة للتتبع وحساب الأداء التراكمي</summary>
    Task<bool> StartSessionAsync(int sessionId, CancellationToken ct = default);

    /// <summary>إنهاء جلسة واسترجاع ملخص الأداء</summary>
    Task<SessionSummary?> EndSessionAsync(int sessionId, CancellationToken ct = default);

    /// <summary>التحقق من صحة الاتصال بـ Python Server</summary>
    Task<bool> CheckHealthAsync(CancellationToken ct = default);

    /// <summary>إعادة تشغيل Python Server</summary>
    Task<bool> RestartServerAsync();

    /// <summary>رقم الإصدار من Python Server</summary>
    Task<string> GetVersionAsync();
}

/// <summary>
/// نتيجة تحليل إطار واحد من Python Server
/// </summary>
public record PoseResult(
    bool PersonDetected,
    List<PoseLandmark> Landmarks,
    Dictionary<string, float> JointAngles,
    float Score,
    Dictionary<string, JointFrameStat>? FrameStats,
    float ProcessingTimeMs,
    Dictionary<string, float>? Velocities = null,
    Dictionary<string, float>? Accelerations = null,
    Dictionary<int, List<TrajectoryPointDto>>? Trajectories = null,
    CenterOfMassDto? CenterOfMass = null,
    List<PhaseDto>? Phases = null,
    SymmetryDto? Symmetry = null
);

/// <summary>
/// إحصائيات المفصل في الإطار الحالي
/// </summary>
public record JointFrameStat(
    float Angle,
    float Velocity,
    float Deviation
);

/// <summary>
/// ملخص الجلسة من سيرفر Python
/// </summary>
public record SessionSummary(
    int SessionId,
    float DurationSeconds,
    int FrameCount,
    float AverageFps,
    float AverageScore
);

/// <summary>
/// نقطة واحدة من 33 نقطة MediaPipe
/// </summary>
public record PoseLandmark(
    int Index,
    float X,
    float Y,
    float Z,
    float Visibility
);

public record TrajectoryPointDto(
    float X,
    float Y,
    float Z,
    float Timestamp
);

public record CenterOfMassDto(
    float X,
    float Y,
    float Z,
    float Mass
);

public record PhaseDto(
    string Name,
    string NameAr,
    float StartTime,
    float EndTime,
    float Duration,
    string Description
);

public record SymmetryDto(
    Dictionary<string, float> SymmetryScores,
    Dictionary<string, float> Differences,
    float Overall,
    List<string> Alerts,
    string Rating
);
