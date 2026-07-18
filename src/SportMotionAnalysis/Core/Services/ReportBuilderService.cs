using SkiaSharp;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Reports;
using SportMotionAnalysis.Data.Repositories;
using System.Text.Json;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// يبني بيانات التقارير من النماذج الموجودة في قاعدة البيانات
/// ويولّد رسوم بيانية بـ SkiaSharp
/// </summary>
public class ReportBuilderService
{
    private readonly SessionRepository    _sessionRepo;
    private readonly JointAngleRepository _angleRepo;
    private readonly AthleteRepository    _athleteRepo;

    public ReportBuilderService(
        SessionRepository    sessionRepo,
        JointAngleRepository angleRepo,
        AthleteRepository    athleteRepo)
    {
        _sessionRepo = sessionRepo;
        _angleRepo   = angleRepo;
        _athleteRepo = athleteRepo;
    }

    // ════════════════════════════════════════════════════════
    // بناء بيانات تقرير جلسة واحدة
    // ════════════════════════════════════════════════════════
    public async Task<SessionReportData> BuildSessionReportDataAsync(int sessionId)
    {
        var session = await _sessionRepo.GetFullSessionAsync(sessionId)
            ?? throw new ArgumentException($"الجلسة {sessionId} غير موجودة");

        var angles = await _angleRepo.GetBySessionAsync(sessionId);

        var summaries = BuildJointSummaries(angles);
        var chartB64  = GenerateAngleChart(angles, summaries.Select(s => s.JointName).ToList());

        return new SessionReportData
        {
            // بيانات الرياضي
            AthleteName   = session.Athlete?.Name   ?? "-",
            AthleteGender = session.Athlete?.Gender,
            AthleteAge    = session.Athlete?.Age,
            AthleteWeight = session.Athlete?.Weight,
            AthleteHeight = session.Athlete?.Height,
            AthleteSport  = session.Athlete?.Sport,

            // بيانات الجلسة
            SessionId    = session.Id,
            RecordedAt   = session.RecordedAt,
            MovementType = TranslateMovement(session.MovementType),
            Score        = session.Score,
            DurationSec  = session.DurationSeconds,
            TotalFrames  = session.TotalFrames,
            Notes        = session.Notes,
            CreatorName  = session.Creator?.Username ?? "-",

            JointSummaries  = summaries,
            AngleChartBase64 = chartB64,

            MovementPhases   = session.MovementPhases.ToList(),
            SymmetryResult   = session.SymmetryResult,
            CenterOfMassData = session.CenterOfMassData.ToList()
        };
    }

    // ════════════════════════════════════════════════════════
    // بناء بيانات تقرير المقارنة
    // ════════════════════════════════════════════════════════
    public async Task<ComparisonReportData> BuildComparisonDataAsync(int sessionId, ReferenceMovement reference)
    {
        var sessionData = await BuildSessionReportDataAsync(sessionId);

        // تحليل JSON المرجعي
        var refDict = new Dictionary<string, (float Min, float Max)>();
        try
        {
            var doc = JsonDocument.Parse(reference.AnglesJson);
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                float min = prop.Value.GetProperty("min").GetSingle();
                float max = prop.Value.GetProperty("max").GetSingle();
                refDict[prop.Name.ToLower()] = (min, max);
            }
        }
        catch { /* ignore malformed json */ }

        var rows = sessionData.JointSummaries.Select(s =>
        {
            var key      = s.JointName.ToLower().Replace(" ", "_");
            var hasRef   = refDict.TryGetValue(key, out var range);
            var inRange  = hasRef && s.AvgAngle >= range.Min && s.AvgAngle <= range.Max;
            return new JointComparisonRow
            {
                JointName  = s.JointName,
                ActualAvg  = s.AvgAngle,
                RefMin     = hasRef ? range.Min : 0,
                RefMax     = hasRef ? range.Max : 0,
                InRange    = inRange,
                Status     = inRange ? "✓ مثالي" : "تحسين مطلوب"
            };
        }).ToList();

        return new ComparisonReportData
        {
            Session              = sessionData,
            ReferenceName        = reference.MovementName,
            ReferenceDescription = reference.Description,
            Rows                 = rows
        };
    }

    // ════════════════════════════════════════════════════════
    // بناء بيانات تقرير التقدم
    // ════════════════════════════════════════════════════════
    public async Task<ProgressReportData> BuildProgressDataAsync(int athleteId, int sessionCount)
    {
        var athlete  = await _athleteRepo.GetByIdAsync(athleteId)
            ?? throw new ArgumentException($"الرياضي {athleteId} غير موجود");
        var sessions = await _sessionRepo.GetByAthleteAsync(athleteId, sessionCount);

        var rows = sessions.Select(s => new ProgressRow
        {
            Date     = s.RecordedAt,
            Movement = TranslateMovement(s.MovementType),
            Score    = s.Score,
            Frames   = s.TotalFrames,
            Duration = s.DurationSeconds
        }).ToList();

        var trendB64 = GenerateTrendChart(rows);

        return new ProgressReportData
        {
            AthleteName  = athlete.Name,
            SessionCount = rows.Count,
            Rows         = rows,
            TrendChartBase64 = trendB64
        };
    }

    // ════════════════════════════════════════════════════════
    // حساب ملخصات المفاصل
    // ════════════════════════════════════════════════════════
    private static List<JointSummary> BuildJointSummaries(List<JointAngle> angles)
    {
        return angles
            .GroupBy(a => a.JointName)
            .OrderBy(g => (int)g.Key)
            .Select(g =>
            {
                var vals = g.Select(a => a.Angle).ToList();
                return new JointSummary
                {
                    JointName    = TranslateJoint(g.Key),
                    AvgAngle     = vals.Average(),
                    MinAngle     = vals.Min(),
                    MaxAngle     = vals.Max(),
                    AvgDeviation = g.Select(a => a.Deviation).Average(),
                    Samples      = vals.Count
                };
            })
            .ToList();
    }

    // ════════════════════════════════════════════════════════
    // رسم بياني: متوسط زوايا المفاصل (Bar Chart)
    // ════════════════════════════════════════════════════════
    private static string? GenerateAngleChart(List<JointAngle> angles, List<string> jointNames)
    {
        if (!angles.Any()) return null;

        try
        {
            const int W = 700, H = 280;
            using var bmp    = new SKBitmap(W, H);
            using var canvas = new SKCanvas(bmp);

            canvas.Clear(SKColors.White);

            var grouped = angles.GroupBy(a => a.JointName)
                                .OrderBy(g => (int)g.Key)
                                .ToList();

            if (!grouped.Any()) return null;

            float maxVal  = grouped.SelectMany(g => g.Select(a => a.Angle)).Max();
            float barW    = (W - 80f) / grouped.Count;
            float padL    = 60f;
            float padB    = 50f;
            float chartH  = H - padB - 20f;

            // ألوان شريطية
            var colors = new[]
            {
                SKColor.Parse("#5C2D91"), SKColor.Parse("#7C3AED"),
                SKColor.Parse("#00D2FF"), SKColor.Parse("#22C55E"),
                SKColor.Parse("#F59E0B"), SKColor.Parse("#EF4444"),
                SKColor.Parse("#8B5CF6"), SKColor.Parse("#06B6D4"),
                SKColor.Parse("#10B981"), SKColor.Parse("#F97316"),
            };

            using var paint = new SKPaint { IsAntialias = true };

            // خطوط الشبكة
            paint.Color       = SKColor.Parse("#E5E7EB");
            paint.StrokeWidth = 1;
            for (int g = 0; g <= 4; g++)
            {
                float y = (H - padB) - (chartH * g / 4f);
                canvas.DrawLine(padL, y, W - 10, y, paint);

                paint.Color = SKColor.Parse("#6B7280");
                using var textPaint = new SKPaint
                {
                    IsAntialias = true,
                    TextSize    = 10,
                    Color       = SKColor.Parse("#6B7280")
                };
                canvas.DrawText($"{maxVal * g / 4:F0}°", 2, y + 4, textPaint);
                paint.Color = SKColor.Parse("#E5E7EB");
            }

            // الأعمدة
            for (int i = 0; i < grouped.Count; i++)
            {
                var g    = grouped[i];
                float avg = g.Select(a => a.Angle).Average();
                float h  = (avg / maxVal) * chartH;
                float x  = padL + i * barW + barW * 0.15f;
                float bw = barW * 0.7f;
                float y  = (H - padB) - h;

                paint.Color = colors[i % colors.Length];
                paint.Style = SKPaintStyle.Fill;
                canvas.DrawRect(x, y, bw, h, paint);

                // اسم المفصل
                using var lblPaint = new SKPaint
                {
                    IsAntialias = true,
                    TextSize    = 8,
                    Color       = SKColor.Parse("#374151")
                };
                var lbl     = TranslateJoint(g.Key);
                var lblX    = x + bw / 2 - (lbl.Length * 2.5f);
                canvas.DrawText(lbl, lblX, H - padB + 15, lblPaint);

                // القيمة فوق العمود
                using var valPaint = new SKPaint
                {
                    IsAntialias = true,
                    TextSize    = 9,
                    Color       = colors[i % colors.Length]
                };
                canvas.DrawText($"{avg:F1}", x + bw / 2 - 10, y - 4, valPaint);
            }

            using var stream = new MemoryStream();
            bmp.Encode(stream, SKEncodedImageFormat.Png, 95);
            return Convert.ToBase64String(stream.ToArray());
        }
        catch
        {
            return null;
        }
    }

    // ════════════════════════════════════════════════════════
    // رسم بياني: منحنى تطور الأداء (Line Chart)
    // ════════════════════════════════════════════════════════
    private static string? GenerateTrendChart(List<ProgressRow> rows)
    {
        var scored = rows.Where(r => r.Score.HasValue).ToList();
        if (scored.Count < 2) return null;

        try
        {
            const int W = 700, H = 250;
            using var bmp    = new SKBitmap(W, H);
            using var canvas = new SKCanvas(bmp);
            canvas.Clear(SKColors.White);

            float padL = 55f, padB = 40f;
            float chartW = W - padL - 15f;
            float chartH = H - padB - 20f;

            // الشبكة
            using var gridPaint = new SKPaint
            {
                Color       = SKColor.Parse("#E5E7EB"),
                StrokeWidth = 1,
                IsAntialias = true
            };
            for (int g = 0; g <= 5; g++)
            {
                float y = (H - padB) - (chartH * g / 5f);
                canvas.DrawLine(padL, y, W - 15, y, gridPaint);

                using var txtP = new SKPaint { IsAntialias = true, TextSize = 10, Color = SKColor.Parse("#6B7280") };
                canvas.DrawText($"{g * 20}%", 2, y + 4, txtP);
            }

            // نقاط المنحنى
            var pts = scored.Select((r, i) => new SKPoint(
                padL + i * (chartW / (scored.Count - 1)),
                (H - padB) - (chartH * (float)(r.Score!.Value / 100f))
            )).ToList();

            // المساحة تحت المنحنى
            using var fillPath = new SKPath();
            fillPath.MoveTo(pts[0].X, H - padB);
            foreach (var p in pts) fillPath.LineTo(p.X, p.Y);
            fillPath.LineTo(pts[^1].X, H - padB);
            fillPath.Close();
            using var fillPaint = new SKPaint
            {
                Color       = SKColor.Parse("#7C3AED").WithAlpha(40),
                Style       = SKPaintStyle.Fill,
                IsAntialias = true
            };
            canvas.DrawPath(fillPath, fillPaint);

            // الخط
            using var linePaint = new SKPaint
            {
                Color       = SKColor.Parse("#5C2D91"),
                StrokeWidth = 3,
                Style       = SKPaintStyle.Stroke,
                IsAntialias = true,
                StrokeCap   = SKStrokeCap.Round,
                StrokeJoin  = SKStrokeJoin.Round
            };
            for (int i = 0; i < pts.Count - 1; i++)
                canvas.DrawLine(pts[i], pts[i + 1], linePaint);

            // النقاط والقيم
            using var dotPaint = new SKPaint { Color = SKColor.Parse("#7C3AED"), IsAntialias = true, Style = SKPaintStyle.Fill };
            for (int i = 0; i < pts.Count; i++)
            {
                canvas.DrawCircle(pts[i].X, pts[i].Y, 5, dotPaint);
                using var vp = new SKPaint { IsAntialias = true, TextSize = 9, Color = SKColor.Parse("#5C2D91") };
                canvas.DrawText($"{scored[i].Score:F0}%", pts[i].X - 10, pts[i].Y - 8, vp);

                // التاريخ في الأسفل
                using var dp = new SKPaint { IsAntialias = true, TextSize = 8, Color = SKColor.Parse("#9CA3AF") };
                canvas.DrawText(scored[i].Date.ToString("MM/dd"), pts[i].X - 12, H - padB + 14, dp);
            }

            using var stream = new MemoryStream();
            bmp.Encode(stream, SKEncodedImageFormat.Png, 95);
            return Convert.ToBase64String(stream.ToArray());
        }
        catch
        {
            return null;
        }
    }

    // ─── helpers ─────────────────────────────────────────────
    private static string TranslateJoint(JointName j) => j switch
    {
        JointName.KneeLeft      => "ركبة يسار",
        JointName.KneeRight     => "ركبة يمين",
        JointName.HipLeft       => "ورك يسار",
        JointName.HipRight      => "ورك يمين",
        JointName.ShoulderLeft  => "كتف يسار",
        JointName.ShoulderRight => "كتف يمين",
        JointName.ElbowLeft     => "مرفق يسار",
        JointName.ElbowRight    => "مرفق يمين",
        JointName.AnkleLeft     => "كاحل يسار",
        JointName.AnkleRight    => "كاحل يمين",
        _                       => j.ToString()
    };

    private static string TranslateMovement(MovementType m) => m switch
    {
        MovementType.Squat    => "القرفصاء",
        MovementType.Jump     => "القفز",
        MovementType.Running  => "الجري",
        MovementType.Throw    => "الرمي",
        MovementType.Kick     => "الركلة",
        MovementType.Swim     => "السباحة",
        MovementType.Custom   => "مخصص",
        MovementType.General  => "عام",
        _                     => m.ToString()
    };
}
