using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Interfaces;

/// <summary>
/// واجهة توليد تقارير PDF
/// </summary>
public interface IReportGenerator
{
    /// <summary>توليد تقرير جلسة واحدة PDF</summary>
    Task<string> GenerateSessionReportAsync(Session session, string outputPath);

    /// <summary>توليد تقرير تقدم رياضي (مقارنة N جلسات)</summary>
    Task<string> GenerateProgressReportAsync(int athleteId, int sessionCount, string outputPath);

    /// <summary>توليد تقرير مقارنة (فعلي vs مرجعي)</summary>
    Task<string> GenerateComparisonReportAsync(Session session, ReferenceMovement reference, string outputPath);
}

/// <summary>
/// واجهة تصدير البيانات
/// </summary>
public interface IExportService
{
    /// <summary>تصدير CSV لزوايا المفاصل</summary>
    Task<string> ExportJointAnglesCsvAsync(int sessionId, string outputPath);

    /// <summary>تصدير Excel منسق</summary>
    Task<string> ExportExcelAsync(int sessionId, string outputPath);

    /// <summary>تصدير فيديو محلل مع Skeleton Overlay</summary>
    Task<string> ExportAnalyzedVideoAsync(int sessionId, string outputPath, IProgress<int>? progress = null);
}
