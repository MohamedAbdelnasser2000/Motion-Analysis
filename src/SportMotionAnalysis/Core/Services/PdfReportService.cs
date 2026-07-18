using System.Text.Json;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SkiaSharp;
using SportMotionAnalysis.Reports;
using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// توليد تقارير PDF عربية باستخدام QuestPDF 2024
/// </summary>
public class PdfReportService
{
    // ── ألوان التقرير ────────────────────────────────────────
    private const string ColorPrimary   = "#5C2D91";
    private const string ColorSecondary = "#7C3AED";
    private const string ColorAccent    = "#00D2FF";
    private const string ColorGood      = "#22C55E";
    private const string ColorWarning   = "#F59E0B";
    private const string ColorDanger    = "#EF4444";
    private const string ColorText      = "#1E1E2E";
    private const string ColorLightBg   = "#F5F3FF";
    private const string ColorWhite     = "#FFFFFF";

    static PdfReportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    // ════════════════════════════════════════════════════════
    // تقرير جلسة واحدة PDF
    // ════════════════════════════════════════════════════════
    public Task<string> GenerateSessionReportAsync(SessionReportData data, string outputPath)
    {
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(40);
                page.MarginVertical(30);
                page.DefaultTextStyle(t => t.FontFamily("Tahoma").DirectionFromRightToLeft().FontSize(11).FontColor(ColorText));
                page.ContentFromRightToLeft();

                page.Header().Element(c => BuildHeader(c, "تقرير تحليل الجلسة", data.RecordedAt));
                page.Content().Column(col =>
                {
                    col.Spacing(10);
                    col.Item().Element(c => BuildAthleteCard(c, data));
                    col.Item().Element(c => BuildSessionSummary(c, data));
                    if (data.JointSummaries.Any())
                        col.Item().Element(c => BuildJointTable(c, data.JointSummaries));
                    if (data.MovementPhases.Any())
                        col.Item().Element(c => BuildPhasesTable(c, data.MovementPhases));
                    if (data.SymmetryResult != null)
                        col.Item().Element(c => BuildSymmetryCard(c, data.SymmetryResult));
                    if (data.CenterOfMassData.Any())
                        col.Item().Element(c => BuildCoMSummary(c, data.CenterOfMassData));
                    if (!string.IsNullOrEmpty(data.AngleChartBase64))
                        col.Item().Element(c => BuildChart(c, data.AngleChartBase64, "رسم زوايا المفاصل خلال الجلسة"));
                    if (!string.IsNullOrEmpty(data.Notes))
                        col.Item().Element(c => BuildNotes(c, data.Notes));
                });
                page.Footer().Element(BuildFooter);
            });
        });

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        doc.GeneratePdf(outputPath);
        return Task.FromResult(outputPath);
    }

    // ════════════════════════════════════════════════════════
    // تقرير المقارنة
    // ════════════════════════════════════════════════════════
    public Task<string> GenerateComparisonReportAsync(ComparisonReportData data, string outputPath)
    {
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(40);
                page.MarginVertical(30);
                page.DefaultTextStyle(t => t.FontFamily("Tahoma").DirectionFromRightToLeft().FontSize(11).FontColor(ColorText));
                page.ContentFromRightToLeft();

                page.Header().Element(c => BuildHeader(c, "تقرير مقارنة الأداء", data.Session.RecordedAt));
                page.Content().Column(col =>
                {
                    col.Spacing(10);
                    col.Item().Element(c => BuildAthleteCard(c, data.Session));
                    col.Item().Element(c => BuildComparisonTable(c, data));
                    if (!string.IsNullOrEmpty(data.Session.AngleChartBase64))
                        col.Item().Element(c => BuildChart(c, data.Session.AngleChartBase64, "رسم المقارنة"));
                });
                page.Footer().Element(BuildFooter);
            });
        });

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        doc.GeneratePdf(outputPath);
        return Task.FromResult(outputPath);
    }

    // ════════════════════════════════════════════════════════
    // تقرير التقدم
    // ════════════════════════════════════════════════════════
    public Task<string> GenerateProgressReportAsync(ProgressReportData data, string outputPath)
    {
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(40);
                page.MarginVertical(30);
                page.DefaultTextStyle(t => t.FontFamily("Tahoma").DirectionFromRightToLeft().FontSize(11).FontColor(ColorText));
                page.ContentFromRightToLeft();

                page.Header().Element(c => BuildHeader(c, $"تقرير تقدم: {data.AthleteName}", DateTime.Now));
                page.Content().Column(col =>
                {
                    col.Spacing(10);
                    col.Item().Element(c => BuildProgressTable(c, data));
                    if (!string.IsNullOrEmpty(data.TrendChartBase64))
                        col.Item().Element(c => BuildChart(c, data.TrendChartBase64, "منحنى تطور الأداء"));
                });
                page.Footer().Element(BuildFooter);
            });
        });

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        doc.GeneratePdf(outputPath);
        return Task.FromResult(outputPath);
    }

    // ════════════════════════════════════════════════════════
    // مكونات مشتركة
    // ════════════════════════════════════════════════════════

    private static void BuildHeader(IContainer c, string title, DateTime date)
    {
        c.Column(col =>
        {
            col.Item().Background(ColorPrimary).Padding(15).Row(row =>
            {
                row.RelativeItem().Column(inner =>
                {
                    inner.Item().Text("نظام تحليل الحركة الرياضية")
                        .FontSize(9).FontColor(ColorWhite).Light();
                    inner.Item().Text(title)
                        .FontSize(18).FontColor(ColorWhite).Bold();
                });
                row.ConstantItem(120).Column(inner =>
                {
                    inner.Item().AlignRight().Text(date.ToString("yyyy/MM/dd"))
                        .FontSize(10).FontColor("#E9D5FF");
                    inner.Item().AlignRight().Text(date.ToString("HH:mm"))
                        .FontSize(10).FontColor("#E9D5FF");
                });
            });
            col.Item().Height(3).Background(ColorAccent);
        });
    }

    private static void BuildAthleteCard(IContainer c, SessionReportData data)
    {
        c.Background(ColorLightBg).Border(1).BorderColor("#DDD6FE").Padding(12).Column(col =>
        {
            col.Item().Text("بيانات الرياضي").Bold().FontSize(13).FontColor(ColorPrimary);
            col.Item().Height(6);
            col.Item().Row(row =>
            {
                row.RelativeItem().Column(inner =>
                {
                    inner.Item().Text($"الاسم: {data.AthleteName}").Bold();
                    inner.Item().Text($"العمر: {data.AthleteAge?.ToString() ?? "-"} سنة");
                    inner.Item().Text($"الجنس: {TranslateGender(data.AthleteGender)}");
                });
                row.RelativeItem().Column(inner =>
                {
                    inner.Item().Text($"الوزن: {data.AthleteWeight?.ToString("F1") ?? "-"} كغ");
                    inner.Item().Text($"الطول: {data.AthleteHeight?.ToString("F1") ?? "-"} سم");
                    inner.Item().Text($"الرياضة: {data.AthleteSport ?? "-"}");
                });
                row.RelativeItem().Column(inner =>
                {
                    inner.Item().Text($"المحلل: {data.CreatorName}");
                    inner.Item().Text($"الجلسة #: {data.SessionId}");
                    inner.Item().Text($"التاريخ: {data.RecordedAt:yyyy/MM/dd}");
                });
            });
        });
    }

    private static void BuildSessionSummary(IContainer c, SessionReportData data)
    {
        var score      = data.Score ?? 0;
        var scoreColor = score >= 80 ? ColorGood : score >= 60 ? ColorWarning : ColorDanger;
        var durationMin = data.DurationSec.HasValue ? $"{data.DurationSec / 60:F1} دقيقة" : "-";

        c.Column(col =>
        {
            col.Item().Text("ملخص الجلسة").Bold().FontSize(13).FontColor(ColorPrimary);
            col.Item().Height(6);
            col.Item().Row(row =>
            {
                BuildStatCard(row.RelativeItem(), "درجة الأداء", $"{score:F0}%", scoreColor);
                row.ConstantItem(8);
                BuildStatCard(row.RelativeItem(), "المدة", durationMin, ColorSecondary);
                row.ConstantItem(8);
                BuildStatCard(row.RelativeItem(), "الإطارات", data.TotalFrames?.ToString() ?? "-", ColorSecondary);
                row.ConstantItem(8);
                BuildStatCard(row.RelativeItem(), "نوع الحركة", data.MovementType, ColorPrimary);
            });
        });
    }

    private static void BuildStatCard(IContainer c, string label, string value, string color)
    {
        c.Background(color).Padding(10).Column(col =>
        {
            col.Item().AlignCenter().Text(value).FontSize(18).Bold().FontColor(ColorWhite);
            col.Item().AlignCenter().Text(label).FontSize(9).FontColor(ColorWhite);
        });
    }

    private static void BuildJointTable(IContainer c, List<JointSummary> joints)
    {
        c.Column(col =>
        {
            col.Item().Text("تحليل المفاصل").Bold().FontSize(13).FontColor(ColorPrimary);
            col.Item().Height(6);
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(2.5f);
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                });

                table.Header(header =>
                {
                    string[] headers = { "المفصل", "متوسط°", "أدنى°", "أعلى°", "انحراف°", "عينات" };
                    foreach (var h in headers)
                        header.Cell().Background(ColorPrimary).Padding(6)
                            .Text(h).FontColor(ColorWhite).Bold().FontSize(10);
                });

                bool alt = false;
                foreach (var j in joints)
                {
                    var bg = alt ? ColorLightBg : ColorWhite;
                    alt = !alt;
                    var devColor = Math.Abs(j.AvgDeviation) <= 5 ? ColorGood : ColorWarning;

                    table.Cell().Background(bg).Padding(5).Text(j.JointName).FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text($"{j.AvgAngle:F1}").FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text($"{j.MinAngle:F1}").FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text($"{j.MaxAngle:F1}").FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter()
                        .Text($"{j.AvgDeviation:+0.0;-0.0}°").FontColor(devColor).FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text(j.Samples.ToString()).FontSize(10);
                }
            });
        });
    }

    private static void BuildComparisonTable(IContainer c, ComparisonReportData data)
    {
        c.Column(col =>
        {
            col.Item().Text($"مقارنة مع النموذج: {data.ReferenceName}").Bold().FontSize(13).FontColor(ColorPrimary);
            if (!string.IsNullOrEmpty(data.ReferenceDescription))
                col.Item().Text(data.ReferenceDescription).FontSize(9).FontColor("#666666");
            col.Item().Height(6);
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(2f);
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                    cols.RelativeColumn(1.5f);
                });

                table.Header(header =>
                {
                    string[] headers = { "المفصل", "القيمة الفعلية°", "النطاق المرجعي°", "الحالة" };
                    foreach (var h in headers)
                        header.Cell().Background(ColorPrimary).Padding(6)
                            .Text(h).FontColor(ColorWhite).Bold().FontSize(10);
                });

                bool alt = false;
                foreach (var r in data.Rows)
                {
                    var bg = alt ? ColorLightBg : ColorWhite;
                    alt = !alt;
                    var statusColor = r.InRange ? ColorGood : ColorWarning;

                    table.Cell().Background(bg).Padding(5).Text(r.JointName).FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text($"{r.ActualAvg:F1}").FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text($"{r.RefMin:F0} - {r.RefMax:F0}").FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter()
                        .Text(r.Status).FontColor(statusColor).Bold().FontSize(10);
                }
            });
        });
    }

    private static void BuildProgressTable(IContainer c, ProgressReportData data)
    {
        c.Column(col =>
        {
            col.Item().Text($"سجل تقدم: {data.AthleteName} ({data.SessionCount} جلسة)")
                .Bold().FontSize(13).FontColor(ColorPrimary);
            col.Item().Height(6);
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(1.5f);
                    cols.RelativeColumn(2f);
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                });

                table.Header(header =>
                {
                    string[] headers = { "التاريخ", "نوع الحركة", "الدرجة%", "الإطارات", "المدة(د)" };
                    foreach (var h in headers)
                        header.Cell().Background(ColorPrimary).Padding(6)
                            .Text(h).FontColor(ColorWhite).Bold().FontSize(10);
                });

                bool alt = false;
                foreach (var r in data.Rows)
                {
                    var bg = alt ? ColorLightBg : ColorWhite;
                    alt = !alt;
                    var scoreColor = (r.Score ?? 0) >= 80 ? ColorGood
                                   : (r.Score ?? 0) >= 60 ? ColorWarning : ColorDanger;

                    table.Cell().Background(bg).Padding(5).Text(r.Date.ToString("yyyy/MM/dd")).FontSize(10);
                    table.Cell().Background(bg).Padding(5).Text(r.Movement).FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter()
                        .Text(r.Score.HasValue ? $"{r.Score:F0}" : "-").FontColor(scoreColor).Bold().FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text(r.Frames?.ToString() ?? "-").FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter()
                        .Text(r.Duration.HasValue ? $"{r.Duration / 60:F1}" : "-").FontSize(10);
                }
            });
        });
    }

    private static void BuildChart(IContainer c, string base64, string title)
    {
        c.Column(col =>
        {
            col.Item().Text(title).Bold().FontSize(12).FontColor(ColorPrimary);
            col.Item().Height(6);
            try
            {
                var bytes = Convert.FromBase64String(base64);
                col.Item().MaxHeight(200).Image(bytes).FitWidth();
            }
            catch
            {
                col.Item().Text("تعذّر تحميل الرسم البياني.").FontColor(ColorDanger);
            }
        });
    }

    private static void BuildNotes(IContainer c, string notes)
    {
        c.Background("#FFFBEB").Border(1).BorderColor("#FCD34D").Padding(10).Column(col =>
        {
            col.Item().Text("ملاحظات المحلل").Bold().FontColor(ColorWarning);
            col.Item().Text(notes).FontSize(10);
        });
    }

    private static void BuildFooter(IContainer c)
    {
        c.Row(row =>
        {
            row.RelativeItem().Text(t =>
            {
                t.Span("نظام تحليل الحركة الرياضية — ").FontSize(8).FontColor("#999999");
                t.Span($"تم الإنشاء: {DateTime.Now:yyyy/MM/dd HH:mm}").FontSize(8).FontColor("#999999");
            });
            row.ConstantItem(100).AlignRight().Text(t =>
            {
                t.Span("صفحة ").FontSize(8).FontColor("#999999");
                t.CurrentPageNumber().FontSize(8).FontColor(ColorPrimary).Bold();
                t.Span(" / ").FontSize(8).FontColor("#999999");
                t.TotalPages().FontSize(8).FontColor(ColorPrimary).Bold();
            });
        });
    }

    private static string TranslateGender(string? g) => g switch
    {
        "M" => "ذكر",
        "F" => "أنثى",
        _   => "-"
    };

    private static void BuildPhasesTable(IContainer c, List<MovementPhase> phases)
    {
        c.Column(col =>
        {
            col.Item().Text("مراحل الحركة").Bold().FontSize(13).FontColor(ColorPrimary);
            col.Item().Height(6);
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(2f);
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                });

                table.Header(header =>
                {
                    string[] headers = { "المرحلة", "البداية (ث)", "النهاية (ث)", "المدة (ث)" };
                    foreach (var h in headers)
                        header.Cell().Background(ColorPrimary).Padding(6)
                            .Text(h).FontColor(ColorWhite).Bold().FontSize(10);
                });

                bool alt = false;
                foreach (var p in phases)
                {
                    var bg = alt ? ColorLightBg : ColorWhite;
                    alt = !alt;

                    table.Cell().Background(bg).Padding(5).Text(string.IsNullOrEmpty(p.PhaseNameAr) ? p.PhaseName : p.PhaseNameAr).FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text($"{p.StartTime:F2}").FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text($"{p.EndTime:F2}").FontSize(10);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text($"{p.Duration:F2}").FontSize(10);
                }
            });
        });
    }

    private static void BuildSymmetryCard(IContainer c, SymmetryResult symmetry)
    {
        var scoreColor = symmetry.OverallScore >= 80 ? ColorGood : symmetry.OverallScore >= 60 ? ColorWarning : ColorDanger;
        c.Column(col =>
        {
            col.Item().Text("تحليل التماثل (Symmetry)").Bold().FontSize(13).FontColor(ColorPrimary);
            col.Item().Height(6);
            
            col.Item().Background(ColorLightBg).Border(1).BorderColor("#DDD6FE").Padding(12).Row(row =>
            {
                row.RelativeItem().Column(inner =>
                {
                    inner.Item().Text($"نسبة التماثل الكلية: {symmetry.OverallScore:F1}%")
                         .Bold().FontSize(12).FontColor(scoreColor);
                    inner.Item().Text($"التقييم: {symmetry.Rating}")
                         .FontSize(11).FontColor(ColorText);
                });
                
                try
                {
                    if (!string.IsNullOrEmpty(symmetry.AlertsJson) && symmetry.AlertsJson != "[]")
                    {
                        var alerts = JsonSerializer.Deserialize<List<string>>(symmetry.AlertsJson);
                        if (alerts != null && alerts.Count > 0)
                        {
                            row.RelativeItem().Column(inner =>
                            {
                                inner.Item().Text("ملاحظات:").Bold().FontColor(ColorWarning);
                                foreach (var alert in alerts)
                                {
                                    inner.Item().Text($"- {alert}").FontSize(9);
                                }
                            });
                        }
                    }
                }
                catch { }
            });
        });
    }

    private static void BuildCoMSummary(IContainer c, List<CenterOfMassData> comData)
    {
        float minX = comData.Min(c => c.X), maxX = comData.Max(c => c.X), avgX = comData.Average(c => c.X);
        float minY = comData.Min(c => c.Y), maxY = comData.Max(c => c.Y), avgY = comData.Average(c => c.Y);
        
        c.Column(col =>
        {
            col.Item().Text("إحصائيات مركز الثقل (CoM)").Bold().FontSize(13).FontColor(ColorPrimary);
            col.Item().Height(6);
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(1.5f);
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                });

                table.Header(header =>
                {
                    string[] headers = { "المحور", "المتوسط", "الأدنى", "الأعلى" };
                    foreach (var h in headers)
                        header.Cell().Background(ColorPrimary).Padding(6)
                            .Text(h).FontColor(ColorWhite).Bold().FontSize(10);
                });

                // X Axis
                table.Cell().Background(ColorLightBg).Padding(5).Text("المحور الأفقي (X)").FontSize(10);
                table.Cell().Background(ColorLightBg).Padding(5).AlignCenter().Text($"{avgX:F2}").FontSize(10);
                table.Cell().Background(ColorLightBg).Padding(5).AlignCenter().Text($"{minX:F2}").FontSize(10);
                table.Cell().Background(ColorLightBg).Padding(5).AlignCenter().Text($"{maxX:F2}").FontSize(10);

                // Y Axis
                table.Cell().Background(ColorWhite).Padding(5).Text("المحور الرأسي (Y)").FontSize(10);
                table.Cell().Background(ColorWhite).Padding(5).AlignCenter().Text($"{avgY:F2}").FontSize(10);
                table.Cell().Background(ColorWhite).Padding(5).AlignCenter().Text($"{minY:F2}").FontSize(10);
                table.Cell().Background(ColorWhite).Padding(5).AlignCenter().Text($"{maxY:F2}").FontSize(10);
            });
        });
    }
}
