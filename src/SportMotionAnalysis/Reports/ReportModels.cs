namespace SportMotionAnalysis.Reports;

/// <summary>
/// بيانات ملخصة لجلسة — تُمرر للتقرير
/// </summary>
public class SessionReportData
{
    // ── بيانات الرياضي ──────────────────────────────
    public string AthleteName   { get; set; } = string.Empty;
    public string? AthleteGender { get; set; }
    public int?    AthleteAge    { get; set; }
    public float?  AthleteWeight { get; set; }
    public float?  AthleteHeight { get; set; }
    public string? AthleteSport  { get; set; }

    // ── بيانات الجلسة ──────────────────────────────
    public int      SessionId     { get; set; }
    public DateTime RecordedAt    { get; set; }
    public string   MovementType  { get; set; } = string.Empty;
    public float?   Score         { get; set; }
    public double?  DurationSec   { get; set; }
    public int?     TotalFrames   { get; set; }
    public string?  Notes         { get; set; }
    public string   CreatorName   { get; set; } = string.Empty;

    // ── إحصائيات المفاصل (اسم المفصل ← ملخص) ───────
    public List<JointSummary> JointSummaries { get; set; } = new();

    // ── رسم بياني (base64 PNG) ─────────────────────
    public string? AngleChartBase64 { get; set; }

    // ── البيانات المتقدمة ───────────────────────────
    public List<SportMotionAnalysis.Core.Models.MovementPhase> MovementPhases { get; set; } = new();
    public SportMotionAnalysis.Core.Models.SymmetryResult? SymmetryResult { get; set; }
    public List<SportMotionAnalysis.Core.Models.CenterOfMassData> CenterOfMassData { get; set; } = new();
}

public class JointSummary
{
    public string JointName    { get; set; } = string.Empty;
    public float  AvgAngle     { get; set; }
    public float  MinAngle     { get; set; }
    public float  MaxAngle     { get; set; }
    public float  AvgDeviation { get; set; }
    public int    Samples      { get; set; }
}

/// <summary>
/// بيانات تقرير المقارنة (فعلي vs مرجعي)
/// </summary>
public class ComparisonReportData
{
    public SessionReportData Session    { get; set; } = new();
    public string  ReferenceName        { get; set; } = string.Empty;
    public string? ReferenceDescription { get; set; }
    public List<JointComparisonRow> Rows { get; set; } = new();
}

public class JointComparisonRow
{
    public string JointName    { get; set; } = string.Empty;
    public float  ActualAvg    { get; set; }
    public float  RefMin       { get; set; }
    public float  RefMax       { get; set; }
    public bool   InRange      { get; set; }
    public string Status       { get; set; } = string.Empty; // "✓ مثالي" / "تحسين مطلوب"
}

/// <summary>
/// بيانات تقرير التقدم (جلسات متعددة)
/// </summary>
public class ProgressReportData
{
    public string  AthleteName  { get; set; } = string.Empty;
    public int     SessionCount { get; set; }
    public List<ProgressRow> Rows { get; set; } = new();
    public string? TrendChartBase64 { get; set; }
}

public class ProgressRow
{
    public DateTime Date      { get; set; }
    public string   Movement  { get; set; } = string.Empty;
    public float?   Score     { get; set; }
    public int?     Frames    { get; set; }
    public double?  Duration  { get; set; }
}
