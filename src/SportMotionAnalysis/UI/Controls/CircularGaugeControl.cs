using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

public class CircularGaugeControl : Control
{
    private float _value = 0f;
    private float _minValue = 0f;
    private float _maxValue = 100f;
    private Color _progressColor = AppTheme.Secondary;
    private Color _trackColor = AppTheme.SurfaceContainerHigh;
    private int _thickness = 8;
    private string _unit = "%";
    private string _title = "Score";

    [Category("Data")]
    public float Value
    {
        get => _value;
        set
        {
            _value = Math.Max(_minValue, Math.Min(_maxValue, value));
            Invalidate();
        }
    }

    [Category("Data")]
    public float MinValue { get => _minValue; set { _minValue = value; Invalidate(); } }
    
    [Category("Data")]
    public float MaxValue { get => _maxValue; set { _maxValue = value; Invalidate(); } }

    [Category("Appearance")]
    public Color ProgressColor { get => _progressColor; set { _progressColor = value; Invalidate(); } }
    
    [Category("Appearance")]
    public Color TrackColor { get => _trackColor; set { _trackColor = value; Invalidate(); } }
    
    [Category("Appearance")]
    public int Thickness { get => _thickness; set { _thickness = value; Invalidate(); } }
    
    [Category("Appearance")]
    public string Unit { get => _unit; set { _unit = value; Invalidate(); } }

    [Category("Appearance")]
    public string Title { get => _title; set { _title = value; Invalidate(); } }

    public CircularGaugeControl()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = new Size(120, 120);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Calculate layout
        int padding = 4;
        int rectSize = Math.Min(Width, Height) - (padding * 2) - _thickness;
        Rectangle arcRect = new Rectangle(
            (Width - rectSize) / 2,
            (Height - rectSize) / 2,
            rectSize,
            rectSize);

        // Draw track
        using var trackPen = new Pen(_trackColor, _thickness);
        trackPen.StartCap = LineCap.Round;
        trackPen.EndCap = LineCap.Round;
        g.DrawArc(trackPen, arcRect, 135, 270); // 135 to 405 (270 sweep)

        // Draw progress
        float range = _maxValue - _minValue;
        float percent = range > 0 ? (_value - _minValue) / range : 0;
        float sweepAngle = 270f * percent;

        if (sweepAngle > 0)
        {
            using var progressPen = new Pen(_progressColor, _thickness);
            progressPen.StartCap = LineCap.Round;
            progressPen.EndCap = LineCap.Round;
            g.DrawArc(progressPen, arcRect, 135, sweepAngle);
        }

        // Draw texts
        var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        
        // Value
        string valText = $"{_value:F0}{_unit}";
        using var valFont = AppTheme.FontHeadline();
        using var valBrush = new SolidBrush(AppTheme.OnSurface);
        g.DrawString(valText, valFont, valBrush, new RectangleF(0, (Height / 2) - 10, Width, 30), format);

        // Title
        using var titleFont = AppTheme.FontCaption();
        using var titleBrush = new SolidBrush(AppTheme.OnSurfaceVariant);
        g.DrawString(_title, titleFont, titleBrush, new RectangleF(0, (Height / 2) + 15, Width, 20), format);
    }
}
