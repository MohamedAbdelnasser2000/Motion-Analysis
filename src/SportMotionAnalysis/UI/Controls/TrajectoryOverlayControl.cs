using System.Drawing;
using System.Drawing.Drawing2D;

namespace SportMotionAnalysis.UI.Controls;

public class TrajectoryOverlayControl : Control
{
    private readonly Queue<PointF> _history = new();
    private int _maxHistory = 60; // 60 إطار تمثل ثانيتين تقريبًا بمعدل 30 إطار/ثانية

    public TrajectoryOverlayControl()
    {
        this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        this.DoubleBuffered = true;
        this.BackColor = Color.Transparent; // ليعمل كطبقة شفافة فوق مشغل الفيديو
    }

    /// <summary>
    /// إضافة نقطة جديدة للمسار (x و y قيم بين 0 و 1 تمثل النسبة من عرض وطول الشاشة)
    /// </summary>
    public void AddPoint(float x, float y)
    {
        if (_history.Count >= _maxHistory) _history.Dequeue();
        _history.Enqueue(new PointF(x, y));
        this.Invalidate();
    }
    
    public void Clear()
    {
        _history.Clear();
        this.Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_history.Count < 2) return;

        var pts = _history.ToArray();
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        for (int i = 0; i < pts.Length - 1; i++)
        {
            // جعل الذيل القديم يتلاشى تدريجياً (تأثير Fade out)
            int alpha = (int)(255 * ((float)i / pts.Length));
            using var pen = new Pen(Color.FromArgb(alpha, Color.Red), 3) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            
            float p1X = pts[i].X * this.Width;
            float p1Y = pts[i].Y * this.Height;
            float p2X = pts[i+1].X * this.Width;
            float p2Y = pts[i+1].Y * this.Height;

            e.Graphics.DrawLine(pen, p1X, p1Y, p2X, p2Y);
        }
    }
}
