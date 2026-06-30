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
    private const int SkeletonHoldMs = 500; // فترة سماح 500ms قبل مسح الهيكل
    
    // روابط النقاط المفصلية لرسم الهيكل وفقاً لنموذج MediaPipe
    private readonly (int, int)[] _connections = new[]
    {
        (11, 12), (11, 13), (13, 15), (12, 14), (14, 16), // الأذرع والكتفين
        (11, 23), (12, 24), (23, 24), // الجذع
        (23, 25), (25, 27), (27, 31), // الساق اليسرى
        (24, 26), (26, 28), (28, 32)  // الساق اليمنى
    };

    public SkeletonRendererControl()
    {
        this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        this.BackColor = Color.Transparent;
    }

    public void UpdateSkeleton(List<PoseLandmark> landmarks)
    {
        if (landmarks != null && landmarks.Count >= 33)
        {
            _landmarks = landmarks;
            _lastValidSkeletonTime = DateTime.UtcNow;
            this.Invalidate();
        }
    }

    private SKColor GetSKColor(Color color)
    {
        return new SKColor(color.R, color.G, color.B, color.A);
    }

    protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
    {
        base.OnPaintSurface(e);
        var canvas = e.Surface.Canvas;
        canvas.Clear(SKColors.Transparent); // خلفية شفافة لتركب فوق الفيديو

        // تحقق من فترة السماح لمنع الوميض والاختفاء المفاجئ
        if (DateTime.UtcNow - _lastValidSkeletonTime > TimeSpan.FromMilliseconds(SkeletonHoldMs))
        {
            _landmarks.Clear();
            return;
        }

        if (_landmarks == null || _landmarks.Count < 33) return;

        float width = e.Info.Width;
        float height = e.Info.Height;

        using var linePaint = new SKPaint
        {
            Color = GetSKColor(AppTheme.SkeletonLine),
            StrokeWidth = 4,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke
        };

        using var pointPaint = new SKPaint
        {
            Color = GetSKColor(AppTheme.SkeletonGood),
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };

        // رسم الخطوط بين المفاصل
        foreach (var (p1, p2) in _connections)
        {
            var lm1 = _landmarks[p1];
            var lm2 = _landmarks[p2];

            // رسم فقط إذا كانت الثقة أعلى من النصف
            if (lm1.Visibility > 0.5f && lm2.Visibility > 0.5f)
            {
                canvas.DrawLine(lm1.X * width, lm1.Y * height, lm2.X * width, lm2.Y * height, linePaint);
            }
        }

        // رسم النقاط فوق الخطوط
        foreach (var lm in _landmarks)
        {
            if (lm.Visibility > 0.5f)
            {
                canvas.DrawCircle(lm.X * width, lm.Y * height, 5, pointPaint);
            }
        }
    }
}
