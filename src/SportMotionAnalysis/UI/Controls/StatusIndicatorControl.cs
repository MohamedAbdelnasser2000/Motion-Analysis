using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

public class StatusIndicatorControl : Control
{
    private Color _indicatorColor = AppTheme.Secondary;
    private int _indicatorSize = 8;
    private int _spacing = 8;
    
    [Category("Appearance")]
    public Color IndicatorColor
    {
        get => _indicatorColor;
        set { _indicatorColor = value; Invalidate(); }
    }

    [Category("Appearance")]
    public int IndicatorSize
    {
        get => _indicatorSize;
        set { _indicatorSize = value; Invalidate(); }
    }

    public StatusIndicatorControl()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        ForeColor = AppTheme.OnSurface;
        Font = AppTheme.FontSmall();
        Size = new Size(100, 24);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int centerY = Height / 2;
        int dotY = centerY - (_indicatorSize / 2);
        
        // Draw Dot
        using var brush = new SolidBrush(_indicatorColor);
        g.FillEllipse(brush, 0, dotY, _indicatorSize, _indicatorSize);
        
        // Draw Text
        using var textBrush = new SolidBrush(ForeColor);
        var stringFormat = new StringFormat
        {
            Alignment = StringAlignment.Near,
            LineAlignment = StringAlignment.Center
        };
        
        Rectangle textRect = new Rectangle(
            _indicatorSize + _spacing, 
            0, 
            Width - (_indicatorSize + _spacing), 
            Height);
            
        g.DrawString(Text, Font, textBrush, textRect, stringFormat);
    }
}
