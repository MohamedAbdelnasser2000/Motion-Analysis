using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

public class AdvancedTimelineControl : UserControl
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TotalFrames { get; set; } = 100;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CurrentFrame { get; set; } = 0;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int InPoint { get; set; } = 0;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int OutPoint { get; set; } = 100;

    public event EventHandler<int>? FrameChanged;

    public AdvancedTimelineControl()
    {
        this.DoubleBuffered = true;
        this.Height = 50;
        this.BackColor = AppTheme.Background;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;

        // Draw background
        g.FillRectangle(new SolidBrush(AppTheme.PrimaryLight), 0, 20, this.Width, 10);

        if (TotalFrames <= 0) return;

        // Draw In/Out points
        float inX = (float)InPoint / TotalFrames * this.Width;
        float outX = (float)OutPoint / TotalFrames * this.Width;
        g.FillRectangle(new SolidBrush(Color.FromArgb(100, AppTheme.Accent)), inX, 20, outX - inX, 10);

        // Draw current frame scrubber
        float currentX = (float)CurrentFrame / TotalFrames * this.Width;
        g.FillRectangle(new SolidBrush(AppTheme.StatusRed), currentX - 2, 10, 4, 30);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (e.Button == MouseButtons.Left && TotalFrames > 0)
        {
            float ratio = (float)e.X / this.Width;
            CurrentFrame = (int)(ratio * TotalFrames);
            if (CurrentFrame < 0) CurrentFrame = 0;
            if (CurrentFrame > TotalFrames) CurrentFrame = TotalFrames;

            FrameChanged?.Invoke(this, CurrentFrame);
            this.Invalidate();
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && TotalFrames > 0)
        {
            float ratio = (float)e.X / this.Width;
            CurrentFrame = (int)(ratio * TotalFrames);
            if (CurrentFrame < 0) CurrentFrame = 0;
            if (CurrentFrame > TotalFrames) CurrentFrame = TotalFrames;

            FrameChanged?.Invoke(this, CurrentFrame);
            this.Invalidate();
        }
    }
}
