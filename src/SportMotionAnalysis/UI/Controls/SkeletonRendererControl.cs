using SkiaSharp;
using SkiaSharp.Views.Desktop;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.UI.Themes;
using System.Drawing;

namespace SportMotionAnalysis.UI.Controls;

public class SkeletonRendererControl : SKControl
{
    private List<PoseLandmark> _landmarks = new();
    private DateTime _lastValidSkeletonTime = DateTime.MinValue;
    private const int SkeletonHoldMs = 500;

    // روابط النقاط المفصلية وفق نموذج MediaPipe
    private readonly (int, int)[] _connections = new[]
    {
        (11, 12), (11, 13), (13, 15), (12, 14), (14, 16),
        (11, 23), (12, 24), (23, 24),
        (23, 25), (25, 27), (27, 31),
        (24, 26), (26, 28), (28, 32)
    };

    // بيانات Overlay
    private Dictionary<int, List<TrajectoryPointDto>>? _trajectories;
    private CenterOfMassDto? _centerOfMass;
    private int _trackedLandmarkId = 16; // معصم ايمن افتراضيا

    public SkeletonRendererControl()
    {
        this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        this.BackColor = Color.Transparent;
    }

    // ── واجهة عامة ──────────────────────────────────────────────

    public void UpdateSkeleton(List<PoseLandmark> landmarks)
    {
        if (landmarks != null && landmarks.Count >= 33)
        {
            _landmarks = landmarks;
            _lastValidSkeletonTime = DateTime.UtcNow;
            this.Invalidate();
        }
    }

    /// <summary>
    /// يحدث بيانات مسار النقطة ومركز الثقل ثم يعيد الرسم.
    /// </summary>
    public void UpdateOverlay(
        Dictionary<int, List<TrajectoryPointDto>>? trajectories,
        CenterOfMassDto? centerOfMass,
        int trackedLandmarkId = 16)
    {
        _trajectories = trajectories;
        _centerOfMass = centerOfMass;
        _trackedLandmarkId = trackedLandmarkId;
        this.Invalidate();
    }

    /// <summary>يصفر بيانات الـ Overlay</summary>
    public void ClearOverlay()
    {
        _trajectories = null;
        _centerOfMass = null;
        this.Invalidate();
    }

    // ── رسم رئيسي ───────────────────────────────────────────────

    protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
    {
        base.OnPaintSurface(e);
        var canvas = e.Surface.Canvas;
        canvas.Clear(SKColors.Transparent);

        if (DateTime.UtcNow - _lastValidSkeletonTime > TimeSpan.FromMilliseconds(SkeletonHoldMs))
        {
            _landmarks.Clear();
            return;
        }

        if (_landmarks == null || _landmarks.Count < 33) return;

        float w = e.Info.Width;
        float h = e.Info.Height;

        DrawSkeleton(canvas, w, h);
        DrawTrajectory(canvas, w, h);
        DrawCenterOfMass(canvas, w, h);
    }

    // ── رسم الهيكل العظمي ───────────────────────────────────────

    private void DrawSkeleton(SKCanvas canvas, float w, float h)
    {
        using var linePaint = new SKPaint
        {
            Color = ToSKColor(AppTheme.SkeletonLine),
            StrokeWidth = 4,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke
        };
        using var pointPaint = new SKPaint
        {
            Color = ToSKColor(AppTheme.SkeletonGood),
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };

        foreach (var (p1, p2) in _connections)
        {
            var lm1 = _landmarks[p1];
            var lm2 = _landmarks[p2];
            if (lm1.Visibility > 0.5f && lm2.Visibility > 0.5f)
                canvas.DrawLine(lm1.X * w, lm1.Y * h, lm2.X * w, lm2.Y * h, linePaint);
        }

        foreach (var lm in _landmarks)
        {
            if (lm.Visibility > 0.5f)
                canvas.DrawCircle(lm.X * w, lm.Y * h, 5, pointPaint);
        }
    }

    // ── 7.2: مسار النقطة (Trajectory Overlay) ────────────────────

    private void DrawTrajectory(SKCanvas canvas, float w, float h)
    {
        if (_trajectories == null) return;
        if (!_trajectories.TryGetValue(_trackedLandmarkId, out var traj) || traj.Count < 2) return;

        int take = Math.Min(traj.Count, 60);
        var pts = traj.GetRange(traj.Count - take, take);

        using var linePaint = new SKPaint
        {
            Color = new SKColor(0xFF, 0x98, 0x00, 220),
            StrokeWidth = 2.5f,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            PathEffect = SKPathEffect.CreateDash(new float[] { 8f, 4f }, 0)
        };
        using var dotPaint = new SKPaint
        {
            Color = SKColors.Yellow,
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };

        var path = new SKPath();
        path.MoveTo(pts[0].X * w, pts[0].Y * h);
        for (int i = 1; i < pts.Count; i++)
            path.LineTo(pts[i].X * w, pts[i].Y * h);

        canvas.DrawPath(path, linePaint);

        foreach (var pt in pts)
            canvas.DrawCircle(pt.X * w, pt.Y * h, 2.5f, dotPaint);
    }

    // ── 7.3: مركز الثقل (CoM Overlay) ───────────────────────────

    private void DrawCenterOfMass(SKCanvas canvas, float w, float h)
    {
        if (_centerOfMass == null) return;

        float cx = _centerOfMass.X * w;
        float cy = _centerOfMass.Y * h;
        float r = 10f;

        using var fillPaint = new SKPaint
        {
            Color = SKColors.Red.WithAlpha(160),
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };
        canvas.DrawCircle(cx, cy, r, fillPaint);

        using var strokePaint = new SKPaint
        {
            Color = SKColors.White.WithAlpha(220),
            StrokeWidth = 1.5f,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke
        };
        canvas.DrawCircle(cx, cy, r, strokePaint);

        using var crossPaint = new SKPaint
        {
            Color = SKColors.DarkRed,
            StrokeWidth = 2f,
            IsAntialias = true
        };
        canvas.DrawLine(cx - r, cy, cx + r, cy, crossPaint);
        canvas.DrawLine(cx, cy - r, cx, cy + r, crossPaint);

        using var textPaint = new SKPaint
        {
            Color = SKColors.White,
            TextSize = 11f,
            IsAntialias = true
        };
        canvas.DrawText("CoM", cx + r + 3, cy + 4, textPaint);
    }

    // ── مساعد تحويل اللون ────────────────────────────────────────

    private static SKColor ToSKColor(Color c) => new SKColor(c.R, c.G, c.B, c.A);
}
