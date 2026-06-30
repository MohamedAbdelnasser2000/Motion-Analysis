using System.Drawing;
using System.Drawing.Drawing2D;
using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

public class AngleGaugeControl : Control
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public JointName JointName { get; set; } = JointName.KneeLeft;
    
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public float MinIdeal { get; set; } = 45f;
    
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public float MaxIdeal { get; set; } = 90f;
    
    private float _currentAngle = 0f;
    private float _targetAngle = 0f;
    
    private System.Windows.Forms.Timer _animationTimer;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public float CurrentAngle
    {
        get => _currentAngle;
        set
        {
            _targetAngle = value;
            if (!_animationTimer.Enabled) _animationTimer.Start();
        }
    }

    public AngleGaugeControl()
    {
        this.DoubleBuffered = true;
        this.Size = new Size(150, 100);
        
        _animationTimer = new System.Windows.Forms.Timer { Interval = 16 }; // ~60fps
        _animationTimer.Tick += (s, e) =>
        {
            float diff = _targetAngle - _currentAngle;
            if (Math.Abs(diff) < 0.5f)
            {
                _currentAngle = _targetAngle;
                _animationTimer.Stop();
            }
            else
            {
                _currentAngle += diff * 0.2f; // تأثير التدرج الحركي
            }
            this.Invalidate();
        };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(10, 10, this.Width - 20, (this.Height - 30) * 2);
        
        // رسم الخلفية للقوس
        using var bgPen = new Pen(AppTheme.Border, 10) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        e.Graphics.DrawArc(bgPen, rect, 180, 180);

        // تحديد لون القوس بناءً على القيمة المثالية
        Color statusColor = AppTheme.StatusGreen;
        if (_currentAngle < MinIdeal - 15 || _currentAngle > MaxIdeal + 15) statusColor = AppTheme.StatusRed;
        else if (_currentAngle < MinIdeal || _currentAngle > MaxIdeal) statusColor = AppTheme.StatusYellow;

        using var valPen = new Pen(statusColor, 10) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        float sweepAngle = Math.Min(180f, Math.Max(0f, (_currentAngle / 180f) * 180f));
        if (sweepAngle > 0)
        {
            e.Graphics.DrawArc(valPen, rect, 180, sweepAngle);
        }

        // رسم قيمة الزاوية
        string text = $"{Math.Round(_currentAngle, 1)}°";
        var font = AppTheme.GetFont(14, FontStyle.Bold);
        var size = e.Graphics.MeasureString(text, font);
        e.Graphics.DrawString(text, font, new SolidBrush(AppTheme.TextPrimary), 
            (this.Width - size.Width) / 2, this.Height - 35);
            
        // رسم اسم المفصل
        string title = JointName.ToString(); // سيتم تعريبه لاحقاً أو تمرير الاسم المعرب
        var titleFont = AppTheme.GetFont(9);
        var titleSize = e.Graphics.MeasureString(title, titleFont);
        e.Graphics.DrawString(title, titleFont, new SolidBrush(AppTheme.TextSecondary), 
            (this.Width - titleSize.Width) / 2, this.Height - 15);
    }
}
