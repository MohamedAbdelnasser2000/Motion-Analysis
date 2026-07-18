using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

public class GlassCardPanel : Panel
{
    private int _cornerRadius = AppTheme.RadiusXL;
    private Color _cardColor = Color.FromArgb(153, 34, 42, 61); // SurfaceContainer with alpha
    private Color _borderColor = Color.FromArgb(51, 140, 144, 159); // OutlineVariant with alpha
    private int _borderWidth = 1;

    [Category("Appearance")]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = value; Invalidate(); }
    }

    [Category("Appearance")]
    public Color CardColor
    {
        get => _cardColor;
        set { _cardColor = value; Invalidate(); }
    }

    [Category("Appearance")]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    public GlassCardPanel()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent; // Panel background itself is transparent to show parent
        Padding = new Padding(AppTheme.CardPadding);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        // Do not paint background color directly to support transparency 
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
        
        using var path = GetRoundedRectPath(rect, _cornerRadius);
        
        // Fill
        using var brush = new SolidBrush(_cardColor);
        g.FillPath(brush, path);
        
        // Border
        if (_borderWidth > 0)
        {
            using var pen = new Pen(_borderColor, _borderWidth);
            g.DrawPath(pen, path);
        }
    }

    private GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        int d = radius * 2;
        if (d > rect.Width) d = rect.Width;
        if (d > rect.Height) d = rect.Height;

        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
