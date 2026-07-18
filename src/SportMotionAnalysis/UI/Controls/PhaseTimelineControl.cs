using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

public class PhaseTimelineControl : Control
{
    public class TimelinePhase
    {
        public string Name { get; set; } = "";
        public float StartPercent { get; set; } = 0;
        public float EndPercent { get; set; } = 100;
        public Color Color { get; set; } = AppTheme.Secondary;
    }

    private List<TimelinePhase> _phases = new();
    private float _currentProgress = 0f; // 0 to 100

    public PhaseTimelineControl()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = new Size(300, 40);
        
        // Default sample data
        _phases.Add(new TimelinePhase { Name = "Takeoff", StartPercent = 0, EndPercent = 30, Color = AppTheme.PrimaryContainer });
        _phases.Add(new TimelinePhase { Name = "Flight", StartPercent = 30, EndPercent = 70, Color = AppTheme.Tertiary });
        _phases.Add(new TimelinePhase { Name = "Landing", StartPercent = 70, EndPercent = 100, Color = AppTheme.Secondary });
    }

    public void SetPhases(IEnumerable<TimelinePhase> phases)
    {
        _phases.Clear();
        if (phases != null) _phases.AddRange(phases);
        Invalidate();
    }

    [Category("Data")]
    public float CurrentProgress
    {
        get => _currentProgress;
        set { _currentProgress = Math.Max(0, Math.Min(100, value)); Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int trackHeight = 12;
        int trackY = (Height - trackHeight) / 2;
        Rectangle trackRect = new Rectangle(0, trackY, Width, trackHeight);

        // Draw track background
        using (var brush = new SolidBrush(AppTheme.SurfaceContainerHigh))
        {
            AppTheme.FillRoundedRectangle(g, brush, trackRect, trackHeight / 2);
        }

        // Draw phases
        foreach (var phase in _phases)
        {
            float w = (phase.EndPercent - phase.StartPercent) / 100f * Width;
            float x = (phase.StartPercent / 100f) * Width;
            
            RectangleF phaseRect = new RectangleF(x, trackY, w, trackHeight);
            
            // simple clip so phases don't overflow rounded corners
            using (var path = new GraphicsPath())
            {
                path.AddArc(0, trackY, trackHeight, trackHeight, 90, 180);
                path.AddArc(Width - trackHeight, trackY, trackHeight, trackHeight, -90, 180);
                path.CloseFigure();
                g.SetClip(path);
                
                using var brush = new SolidBrush(phase.Color);
                g.FillRectangle(brush, phaseRect);
                g.ResetClip();
            }

            // Draw Label roughly in center of phase if it fits
            using var font = AppTheme.FontCaption();
            var size = g.MeasureString(phase.Name, font);
            if (size.Width < w)
            {
                using var textBrush = new SolidBrush(AppTheme.OnSurfaceVariant);
                g.DrawString(phase.Name, font, textBrush, x + (w - size.Width) / 2, trackY + trackHeight + 2);
            }
        }

        // Draw Playhead
        float headX = (_currentProgress / 100f) * (Width - 4);
        RectangleF headRect = new RectangleF(headX, trackY - 2, 4, trackHeight + 4);
        using (var headBrush = new SolidBrush(AppTheme.OnSurface))
        {
            g.FillRectangle(headBrush, headRect);
        }
    }
}
