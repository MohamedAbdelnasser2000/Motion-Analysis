using ClosedXML.Excel;
using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Data.Repositories;
using SportMotionAnalysis.Reports;
using System.Text.Json;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// تصدير البيانات إلى Excel (XLSX) باستخدام ClosedXML
/// </summary>
public class ExcelExportService
{
    private readonly JointAngleRepository _jointRepo;
    private readonly SessionRepository    _sessionRepo;

    public ExcelExportService(JointAngleRepository jointRepo, SessionRepository sessionRepo)
    {
        _jointRepo   = jointRepo;
        _sessionRepo = sessionRepo;
    }

    // ════════════════════════════════════════════════════════
    // تصدير زوايا مفاصل جلسة واحدة
    // ════════════════════════════════════════════════════════
    public async Task<string> ExportSessionAnglesAsync(int sessionId, string outputPath)
    {
        var session = await _sessionRepo.GetFullSessionAsync(sessionId)
            ?? throw new ArgumentException($"الجلسة {sessionId} غير موجودة");

        var angles = await _jointRepo.GetBySessionAsync(sessionId);

        using var wb = new XLWorkbook();
        wb.Style.Font.FontName = "Arial";

        // ورقة 1: معلومات الجلسة
        BuildSessionInfoSheet(wb, session);

        // ورقة 2: جميع الزوايا الخام
        BuildAnglesRawSheet(wb, angles);

        // ورقة 3: ملخص إحصائي
        BuildSummarySheet(wb, angles, session);

        // ورقة 4: مراحل الحركة
        if (session.MovementPhases.Any())
            BuildPhasesSheet(wb, session.MovementPhases.ToList());

        // ورقة 5: التماثل
        if (session.SymmetryResult != null)
            BuildSymmetrySheet(wb, session.SymmetryResult);

        // ورقة 6: مركز الثقل
        if (session.CenterOfMassData.Any())
            BuildCoMSheet(wb, session.CenterOfMassData.ToList());

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        wb.SaveAs(outputPath);
        return outputPath;
    }

    // ════════════════════════════════════════════════════════
    // ورقة معلومات الجلسة
    // ════════════════════════════════════════════════════════
    private void BuildSessionInfoSheet(XLWorkbook wb, Session session)
    {
        var ws = wb.Worksheets.Add("معلومات الجلسة");
        ws.RightToLeft = true;

        // عنوان
        ws.Cell(1, 1).Value = "نظام تحليل الحركة الرياضية — تقرير الجلسة";
        var titleRange = ws.Range(1, 1, 1, 4);
        titleRange.Merge();
        StyleTitle(ws.Cell(1, 1));

        // بيانات
        var rows = new (string label, string value)[]
        {
            ("رقم الجلسة",        session.Id.ToString()),
            ("الرياضي",           session.Athlete?.Name ?? "-"),
            ("تاريخ التسجيل",    session.RecordedAt.ToString("yyyy/MM/dd HH:mm")),
            ("نوع الحركة",        session.MovementType.ToString()),
            ("درجة الأداء",      session.Score.HasValue ? $"{session.Score:F1}%" : "-"),
            ("المدة (ثانية)",    session.DurationSeconds?.ToString("F1") ?? "-"),
            ("إجمالي الإطارات",  session.TotalFrames?.ToString() ?? "-"),
            ("متوسط FPS",         session.AverageFps?.ToString("F1") ?? "-"),
            ("المحلل",            session.Creator?.Username ?? "-"),
            ("ملاحظات",           session.Notes ?? "-"),
        };

        for (int i = 0; i < rows.Length; i++)
        {
            var (label, value) = rows[i];
            int row = i + 3;
            ws.Cell(row, 1).Value = label;
            ws.Cell(row, 2).Value = value;
            StyleLabel(ws.Cell(row, 1));
            ws.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            if (i % 2 == 0)
                ws.Range(row, 1, row, 4).Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F3FF");
        }

        ws.Columns().AdjustToContents();
        ws.Column(2).Width = 30;
    }

    // ════════════════════════════════════════════════════════
    // ورقة الزوايا الخام
    // ════════════════════════════════════════════════════════
    private void BuildAnglesRawSheet(XLWorkbook wb, List<JointAngle> angles)
    {
        var ws = wb.Worksheets.Add("الزوايا الخام");
        ws.RightToLeft = true;

        // رأس الجدول
        string[] headers = { "رقم الإطار", "المفصل", "الزاوية°", "الانحراف°", "السرعة°/ث", "التسارع°/ث²", "الوقت (ث)", "الثقة" };
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            StyleHeader(cell);
        }

        // بيانات
        for (int i = 0; i < angles.Count; i++)
        {
            var a   = angles[i];
            int row = i + 2;
            ws.Cell(row, 1).Value = a.FrameNumber;
            ws.Cell(row, 2).Value = TranslateJoint(a.JointName);
            ws.Cell(row, 3).Value = Math.Round(a.Angle,        2);
            ws.Cell(row, 4).Value = Math.Round(a.Deviation,    2);
            ws.Cell(row, 5).Value = Math.Round(a.Velocity,     2);
            ws.Cell(row, 6).Value = Math.Round(a.Acceleration, 2);
            ws.Cell(row, 7).Value = Math.Round(a.Timestamp,    3);
            ws.Cell(row, 8).Value = Math.Round(a.Confidence,   3);

            if (row % 2 == 0)
                ws.Range(row, 1, row, 8).Style.Fill.BackgroundColor = XLColor.FromHtml("#FAF9FF");

            // لون الانحراف
            var devCell = ws.Cell(row, 4);
            devCell.Style.Font.FontColor = Math.Abs(a.Deviation) <= 5
                ? XLColor.FromHtml("#16A34A")
                : XLColor.FromHtml("#DC2626");
        }

        // تجميد السطر الأول
        ws.SheetView.FreezeRows(1);
        ws.Columns().AdjustToContents();
    }

    // ════════════════════════════════════════════════════════
    // ورقة الملخص الإحصائي
    // ════════════════════════════════════════════════════════
    private void BuildSummarySheet(XLWorkbook wb, List<JointAngle> angles, Session session)
    {
        var ws = wb.Worksheets.Add("الملخص الإحصائي");
        ws.RightToLeft = true;

        // عنوان
        ws.Cell(1, 1).Value = "الملخص الإحصائي لمفاصل الجلسة";
        ws.Range(1, 1, 1, 7).Merge();
        StyleTitle(ws.Cell(1, 1));

        // رأس الجدول
        string[] headers = { "المفصل", "متوسط°", "أدنى°", "أعلى°", "انحراف معياري°", "متوسط انحراف°", "عدد العينات" };
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(2, i + 1);
            cell.Value = headers[i];
            StyleHeader(cell);
        }

        var grouped = angles.GroupBy(a => a.JointName).OrderBy(g => (int)g.Key).ToList();
        for (int i = 0; i < grouped.Count; i++)
        {
            var g       = grouped[i];
            var vals    = g.Select(a => a.Angle).ToList();
            var devs    = g.Select(a => Math.Abs(a.Deviation)).ToList();
            int row     = i + 3;
            var bg      = i % 2 == 0 ? "#F5F3FF" : "#FFFFFF";

            float avg  = vals.Average();
            float min  = vals.Min();
            float max  = vals.Max();
            float std  = (float)Math.Sqrt(vals.Select(v => Math.Pow(v - avg, 2)).Average());
            float dev  = devs.Average();

            ws.Cell(row, 1).Value = TranslateJoint(g.Key);
            ws.Cell(row, 2).Value = Math.Round(avg, 1);
            ws.Cell(row, 3).Value = Math.Round(min, 1);
            ws.Cell(row, 4).Value = Math.Round(max, 1);
            ws.Cell(row, 5).Value = Math.Round(std, 2);
            ws.Cell(row, 6).Value = Math.Round(dev, 2);
            ws.Cell(row, 7).Value = vals.Count;

            ws.Range(row, 1, row, 7).Style.Fill.BackgroundColor = XLColor.FromHtml(bg);
            ws.Range(row, 1, row, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        }

        ws.Columns().AdjustToContents();
    }

    // ════════════════════════════════════════════════════════
    // أساليب التنسيق
    // ════════════════════════════════════════════════════════
    private static void StyleTitle(IXLCell cell)
    {
        cell.Style.Font.Bold       = true;
        cell.Style.Font.FontSize   = 14;
        cell.Style.Font.FontColor  = XLColor.FromHtml("#5C2D91");
        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#EDE9FE");
        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        cell.Style.Alignment.Vertical   = XLAlignmentVerticalValues.Center;
    }

    private static void StyleHeader(IXLCell cell)
    {
        cell.Style.Font.Bold       = true;
        cell.Style.Font.FontColor  = XLColor.White;
        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#5C2D91");
        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
    }

    private static void StyleLabel(IXLCell cell)
    {
        cell.Style.Font.Bold      = true;
        cell.Style.Font.FontColor = XLColor.FromHtml("#5C2D91");
    }

    private static string TranslateJoint(JointName j) => j switch
    {
        JointName.KneeLeft      => "الركبة اليسرى",
        JointName.KneeRight     => "الركبة اليمنى",
        JointName.HipLeft       => "الورك الأيسر",
        JointName.HipRight      => "الورك الأيمن",
        JointName.ShoulderLeft  => "الكتف الأيسر",
        JointName.ShoulderRight => "الكتف الأيمن",
        JointName.ElbowLeft     => "المرفق الأيسر",
        JointName.ElbowRight    => "المرفق الأيمن",
        JointName.AnkleLeft     => "الكاحل الأيسر",
        JointName.AnkleRight    => "الكاحل الأيمن",
        _                       => j.ToString()
    };

    // ════════════════════════════════════════════════════════
    // ورقة مراحل الحركة
    // ════════════════════════════════════════════════════════
    private void BuildPhasesSheet(XLWorkbook wb, List<MovementPhase> phases)
    {
        var ws = wb.Worksheets.Add("مراحل الحركة");
        ws.RightToLeft = true;

        ws.Cell(1, 1).Value = "مراحل الحركة (Phases)";
        ws.Range(1, 1, 1, 4).Merge();
        StyleTitle(ws.Cell(1, 1));

        string[] headers = { "المرحلة", "بداية (ث)", "نهاية (ث)", "مدة (ث)" };
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(2, i + 1);
            cell.Value = headers[i];
            StyleHeader(cell);
        }

        for (int i = 0; i < phases.Count; i++)
        {
            var p = phases[i];
            int row = i + 3;
            ws.Cell(row, 1).Value = string.IsNullOrEmpty(p.PhaseNameAr) ? p.PhaseName : p.PhaseNameAr;
            ws.Cell(row, 2).Value = Math.Round(p.StartTime, 2);
            ws.Cell(row, 3).Value = Math.Round(p.EndTime, 2);
            ws.Cell(row, 4).Value = Math.Round(p.Duration, 2);

            if (row % 2 == 0)
                ws.Range(row, 1, row, 4).Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F3FF");
        }
        ws.Columns().AdjustToContents();
    }

    // ════════════════════════════════════════════════════════
    // ورقة تحليل التماثل
    // ════════════════════════════════════════════════════════
    private void BuildSymmetrySheet(XLWorkbook wb, SymmetryResult symmetry)
    {
        var ws = wb.Worksheets.Add("التمــاثل");
        ws.RightToLeft = true;

        ws.Cell(1, 1).Value = "تحليل التماثل (Symmetry)";
        ws.Range(1, 1, 1, 2).Merge();
        StyleTitle(ws.Cell(1, 1));

        ws.Cell(2, 1).Value = "النسبة الكلية (%)";
        ws.Cell(2, 2).Value = Math.Round(symmetry.OverallScore, 1);
        StyleLabel(ws.Cell(2, 1));

        ws.Cell(3, 1).Value = "التقييم";
        ws.Cell(3, 2).Value = symmetry.Rating;
        StyleLabel(ws.Cell(3, 1));

        try
        {
            if (!string.IsNullOrEmpty(symmetry.AlertsJson) && symmetry.AlertsJson != "[]")
            {
                var alerts = JsonSerializer.Deserialize<List<string>>(symmetry.AlertsJson);
                if (alerts != null && alerts.Count > 0)
                {
                    ws.Cell(4, 1).Value = "تحذيرات / ملاحظات";
                    StyleLabel(ws.Cell(4, 1));
                    for (int i = 0; i < alerts.Count; i++)
                    {
                        ws.Cell(i + 4, 2).Value = alerts[i];
                    }
                }
            }
        }
        catch { }

        ws.Columns().AdjustToContents();
    }

    // ════════════════════════════════════════════════════════
    // ورقة مركز الثقل
    // ════════════════════════════════════════════════════════
    private void BuildCoMSheet(XLWorkbook wb, List<CenterOfMassData> comData)
    {
        var ws = wb.Worksheets.Add("مركز الثقل");
        ws.RightToLeft = true;

        ws.Cell(1, 1).Value = "مركز الثقل (CoM)";
        ws.Range(1, 1, 1, 4).Merge();
        StyleTitle(ws.Cell(1, 1));

        string[] headers = { "الوقت (ث)", "المحور الأفقي (X)", "المحور الرأسي (Y)", "المحور العمقي (Z)" };
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(2, i + 1);
            cell.Value = headers[i];
            StyleHeader(cell);
        }

        for (int i = 0; i < comData.Count; i++)
        {
            var c = comData[i];
            int row = i + 3;
            ws.Cell(row, 1).Value = Math.Round(c.Timestamp, 3);
            ws.Cell(row, 2).Value = Math.Round(c.X, 3);
            ws.Cell(row, 3).Value = Math.Round(c.Y, 3);
            ws.Cell(row, 4).Value = Math.Round(c.Z, 3);

            if (row % 2 == 0)
                ws.Range(row, 1, row, 4).Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F3FF");
        }
        ws.Columns().AdjustToContents();
    }
}
