using System.Drawing;
using System.Drawing.Drawing2D;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

/// <summary>
/// يعرض إطارات الفيديو ويرسم الهيكل العظمي مباشرة فوق المنطقة الصحيحة للصورة.
/// الدمج هنا يضمن أن إحداثيات MediaPipe (0-1) تُحوَّل بشكل صحيح لمنطقة الصورة الفعلية.
/// </summary>
public class VideoPlayerControl : Control
{
    private Image? _currentFrame;
    private string _statusText = "الكاميرا مغلقة";
    private List<PoseLandmark> _landmarks = new();
    private List<PoseLandmark> _displayedLandmarks = new(); 
    private DateTime _lastValidSkeletonTime = DateTime.MinValue;
    private const int SkeletonHoldMs = 500; // فترة سماح 500ms قبل مسح الهيكل

    // روابط النقاط المفصلية وفقاً لنموذج MediaPipe Pose
    private readonly (int, int)[] _connections = new[]
    {
        (11, 12), (11, 13), (13, 15), (12, 14), (14, 16), // الأذرع والكتفين
        (11, 23), (12, 24), (23, 24),                      // الجذع
        (23, 25), (25, 27), (27, 31),                      // الساق اليسرى
        (24, 26), (26, 28), (28, 32)                       // الساق اليمنى
    };

    // حدود الصورة الفعلية داخل الـ control (يُحدَّث مع كل رسمة)
    private Rectangle _imageRect = Rectangle.Empty;

    private float _zoomFactor = 1.0f;
    private PointF _panOffset = new PointF(0, 0);
    private bool _isDragging = false;
    private Point _lastMousePos;

    public VideoPlayerControl()
    {
        this.DoubleBuffered = true;
        this.BackColor = Color.Black;
        this.Cursor = Cursors.Default;
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        float oldZoom = _zoomFactor;
        
        if (e.Delta > 0)
            _zoomFactor = Math.Min(_zoomFactor * 1.2f, 10.0f); // Max zoom 10x
        else
            _zoomFactor = Math.Max(_zoomFactor / 1.2f, 1.0f);  // Min zoom 1x

        if (_zoomFactor == 1.0f)
        {
            _panOffset = new PointF(0, 0); // Reset pan if zoomed out completely
        }
        else
        {
            // Center zoom on mouse position
            float zoomRatio = _zoomFactor / oldZoom;
            float mouseX = e.X - (this.Width / 2f);
            float mouseY = e.Y - (this.Height / 2f);
            
            _panOffset.X = mouseX - (mouseX - _panOffset.X) * zoomRatio;
            _panOffset.Y = mouseY - (mouseY - _panOffset.Y) * zoomRatio;
        }
        
        this.Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && _zoomFactor > 1.0f)
        {
            _isDragging = true;
            _lastMousePos = e.Location;
            this.Cursor = Cursors.SizeAll;
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_isDragging)
        {
            _panOffset.X += (e.X - _lastMousePos.X);
            _panOffset.Y += (e.Y - _lastMousePos.Y);
            _lastMousePos = e.Location;
            this.Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == MouseButtons.Left)
        {
            _isDragging = false;
            this.Cursor = Cursors.Default;
        }
    }

    // تم إزالة مؤقت Lerp لأن التحديث السريع يمنع التأخير

    public void UpdateFrame(Image? frame)
    {
        if (frame == null)
        {
            var old2 = _currentFrame;
            _currentFrame = null;
            this.Invalidate();
            old2?.Dispose();
            return;
        }
        var old = _currentFrame;
        _currentFrame = (Image)frame.Clone();
        
        // تحديث تدريجي للنقاط مع كل إطار فيديو جديد لضمان الانسيابية الكاملة
        UpdateLerp();

        this.Invalidate();
        old?.Dispose();
    }

    private CenterOfMassDto? _centerOfMass = null;
    private Dictionary<int, List<TrajectoryPointDto>>? _trajectories = null;

    /// <summary>
    /// يُحدِّث قائمة نقاط الهيكل العظمي ويُعيد الرسم
    /// </summary>
    public void UpdateSkeleton(List<PoseLandmark> landmarks, CenterOfMassDto? com = null, Dictionary<int, List<TrajectoryPointDto>>? trajectories = null)
    {
        if (landmarks != null && landmarks.Count >= 33)
        {
            _landmarks = landmarks; // تعيين الهدف فقط
            _centerOfMass = com;
            _trajectories = trajectories;
            _lastValidSkeletonTime = DateTime.UtcNow;
            
            // تهيئة أولية إذا كانت القائمة فارغة
            if (_displayedLandmarks.Count != landmarks.Count)
            {
                _displayedLandmarks = landmarks.ToList();
            }
            
            this.Invalidate(); // تحديث الرسم
        }
    }

    private void UpdateLerp()
    {
        if (_landmarks == null || _landmarks.Count == 0) return;

        if (_displayedLandmarks.Count != _landmarks.Count)
        {
            _displayedLandmarks = _landmarks.ToList();
            return;
        }

        // معامل التنعيم (0.65f) يحقق استجابة سريعة جداً مع الحفاظ على الانسيابية
        const float lerpFactor = 0.65f; 
        for (int i = 0; i < _landmarks.Count; i++)
        {
            var target = _landmarks[i];
            var current = _displayedLandmarks[i];

            float dx = target.X - current.X;
            float dy = target.Y - current.Y;

            if (Math.Abs(dx) > 0.0001f || Math.Abs(dy) > 0.0001f)
            {
                _displayedLandmarks[i] = new PoseLandmark(
                    target.Index,
                    current.X + dx * lerpFactor,
                    current.Y + dy * lerpFactor,
                    target.Z,
                    target.Visibility
                );
            }
        }
    }

    public void SetStatus(string status)
    {
        _statusText = status;
        this.Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;

        if (_currentFrame != null)
        {
            // حساب منطقة الصورة مع الحفاظ على نسبة العرض/الارتفاع
            float aspect = (float)_currentFrame.Width / _currentFrame.Height;
            float ctrlAspect = (float)this.Width / this.Height;

            int drawW, drawH, drawX, drawY;
            if (ctrlAspect > aspect)
            {
                drawH = this.Height;
                drawW = (int)(drawH * aspect);
                drawX = (this.Width - drawW) / 2;
                drawY = 0;
            }
            else
            {
                drawW = this.Width;
                drawH = (int)(drawW / aspect);
                drawX = 0;
                drawY = (this.Height - drawH) / 2;
            }

            // Apply Zoom and Pan transformations
            g.TranslateTransform(this.Width / 2f + _panOffset.X, this.Height / 2f + _panOffset.Y);
            g.ScaleTransform(_zoomFactor, _zoomFactor);
            g.TranslateTransform(-this.Width / 2f, -this.Height / 2f);

            _imageRect = new Rectangle(drawX, drawY, drawW, drawH);

            g.InterpolationMode = InterpolationMode.Low;
            g.DrawImage(_currentFrame, drawX, drawY, drawW, drawH);

            // رسم الهيكل فوق الصورة بالإحداثيات الصحيحة
            DrawSkeleton(g, drawX, drawY, drawW, drawH);

            // Reset transform for UI elements
            g.ResetTransform();
            
            // رسم الحالة في أسفل الصورة
            if (!string.IsNullOrEmpty(_statusText))
            {
                var font = AppTheme.GetFont(10);
                var statusSize = g.MeasureString(_statusText, font);
                var statusRect = new RectangleF(10, this.Height - statusSize.Height - 10, statusSize.Width + 8, statusSize.Height + 4);
                g.FillRectangle(new SolidBrush(Color.FromArgb(160, 0, 0, 0)), statusRect);
                g.DrawString(_statusText, font, Brushes.White, statusRect.X + 4, statusRect.Y + 2);
            }
        }
        else
        {
            _imageRect = Rectangle.Empty;
            var font = AppTheme.GetFont(14);
            var size = g.MeasureString(_statusText, font);
            g.DrawString(_statusText, font, Brushes.White,
                (this.Width - size.Width) / 2, (this.Height - size.Height) / 2);
        }
    }

    private void DrawSkeleton(Graphics g, int originX, int originY, int width, int height)
    {
        // تحقق من فترة السماح لمنع الوميض والاختفاء المفاجئ
        if (DateTime.UtcNow - _lastValidSkeletonTime > TimeSpan.FromMilliseconds(SkeletonHoldMs))
        {
            _displayedLandmarks.Clear();
            return;
        }

        if (_displayedLandmarks == null || _displayedLandmarks.Count < 33) return;

        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var linePen = new Pen(Color.FromArgb(220, 0, 180, 255), 3f);
        using var jointBrush = new SolidBrush(Color.FromArgb(255, 0, 220, 100));
        using var lowConfBrush = new SolidBrush(Color.FromArgb(180, 255, 80, 80));

        // رسم الخطوط بين المفاصل
        foreach (var (p1, p2) in _connections)
        {
            if (p1 >= _displayedLandmarks.Count || p2 >= _displayedLandmarks.Count) continue;

            var lm1 = _displayedLandmarks[p1];
            var lm2 = _displayedLandmarks[p2];

            if (lm1.Visibility > 0.1f && lm2.Visibility > 0.1f)
            {
                float x1 = originX + lm1.X * width;
                float y1 = originY + lm1.Y * height;
                float x2 = originX + lm2.X * width;
                float y2 = originY + lm2.Y * height;
                g.DrawLine(linePen, x1, y1, x2, y2);
            }
        }

        // رسم النقاط فوق الخطوط
        foreach (var lm in _displayedLandmarks)
        {
            if (lm.Visibility > 0.1f)
            {
                float cx = originX + lm.X * width;
                float cy = originY + lm.Y * height;
                float r = 6f;
                var brush = lm.Visibility > 0.7f ? jointBrush : lowConfBrush;
                g.FillEllipse(brush, cx - r, cy - r, r * 2, r * 2);
            }
        }

        // رسم مركز الثقل (Center of Mass)
        if (_centerOfMass != null)
        {
            float cx = originX + _centerOfMass.X * width;
            float cy = originY + _centerOfMass.Y * height;
            float r = 8f;
            
            using var comBrush = new SolidBrush(Color.Yellow);
            using var comPen = new Pen(Color.Red, 2f);
            
            g.FillEllipse(comBrush, cx - r, cy - r, r * 2, r * 2);
            g.DrawEllipse(comPen, cx - r, cy - r, r * 2, r * 2);
            
            // رسم خط أفقي وعمودي خفيف حول مركز الثقل كعلامة تقاطع
            using var crossPen = new Pen(Color.FromArgb(150, 255, 0, 0), 1f);
            g.DrawLine(crossPen, cx - 15, cy, cx + 15, cy);
            g.DrawLine(crossPen, cx, cy - 15, cx, cy + 15);
        }

        // رسم مسارات النقاط (Trajectories)
        if (_trajectories != null)
        {
            using var trajPen = new Pen(Color.FromArgb(180, 255, 255, 0), 2f) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };
            foreach (var kvp in _trajectories)
            {
                var points = kvp.Value;
                if (points.Count < 2) continue;
                
                for (int i = 1; i < points.Count; i++)
                {
                    var p1 = points[i - 1];
                    var p2 = points[i];
                    
                    float x1 = originX + p1.X * width;
                    float y1 = originY + p1.Y * height;
                    float x2 = originX + p2.X * width;
                    float y2 = originY + p2.Y * height;
                    
                    g.DrawLine(trajPen, x1, y1, x2, y2);
                }
            }
        }
    }
}
