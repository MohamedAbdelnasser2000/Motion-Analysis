using System.Drawing;
using System.Drawing.Drawing2D;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

public class TimelineControl : Control
{
    private int _currentFrame = 0;
    private int _totalFrames = 100;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int CurrentFrame
    {
        get => _currentFrame;
        set { _currentFrame = Math.Max(0, Math.Min(value, _totalFrames)); this.Invalidate(); }
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int TotalFrames
    {
        get => _totalFrames;
        set { _totalFrames = Math.Max(1, value); this.Invalidate(); }
    }

    public event EventHandler<int>? FrameSeek;

    public TimelineControl()
    {
        this.DoubleBuffered = true;
        this.Height = 40;
        this.Cursor = Cursors.Hand;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        SeekToMouse(e.X);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (e.Button == MouseButtons.Left)
        {
            SeekToMouse(e.X);
        }
    }

    private void SeekToMouse(int mouseX)
    {
        float ratio = (float)mouseX / this.Width;
        CurrentFrame = (int)(ratio * _totalFrames);
        FrameSeek?.Invoke(this, CurrentFrame);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // رسم المسار (Track)
        var trackRect = new Rectangle(10, this.Height / 2 - 2, this.Width - 20, 4);
        using var bgBrush = new SolidBrush(AppTheme.BorderDark);
        e.Graphics.FillRectangle(bgBrush, trackRect);

        // رسم الامتلاء (Fill)
        float ratio = (float)_currentFrame / Math.Max(1, _totalFrames);
        int fillWidth = (int)(ratio * (this.Width - 20));
        var fillRect = new Rectangle(10, this.Height / 2 - 2, fillWidth, 4);
        using var fillBrush = new SolidBrush(AppTheme.Primary);
        e.Graphics.FillRectangle(fillBrush, fillRect);

        // رسم المقبض (Thumb)
        int thumbX = 10 + fillWidth;
        var thumbRect = new Rectangle(thumbX - 6, this.Height / 2 - 6, 12, 12);
        AppTheme.FillRoundedRectangle(e.Graphics, fillBrush, thumbRect, 6);
    }
}
