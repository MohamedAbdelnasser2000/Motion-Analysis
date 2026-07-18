using System.Drawing;
using System.Drawing.Drawing2D;
using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

/// <summary>
/// عداد مفصلي احترافي بتصميم بطاقة مضغوطة:
/// قوس نصف دائري كبير + قيمة رقمية + اسم المفصل
/// </summary>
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

    // خريطة أسماء المفاصل بالعربية
    private static readonly Dictionary<JointName, string> _arabicNames = new()
    {
        { JointName.ElbowLeft,    "كوع أيسر"   },
        { JointName.ElbowRight,   "كوع أيمن"   },
        { JointName.KneeLeft,     "ركبة يسرى"  },
        { JointName.KneeRight,    "ركبة يمنى"  },
        { JointName.HipLeft,      "ورك أيسر"   },
        { JointName.HipRight,     "ورك أيمن"   },
        { JointName.ShoulderLeft, "كتف أيسر"   },
        { JointName.ShoulderRight,"كتف أيمن"   },
        { JointName.AnkleLeft,    "كاحل أيسر"  },
        { JointName.AnkleRight,   "كاحل أيمن"  },
    };

    public AngleGaugeControl()
    {
        this.DoubleBuffered = true;
        this.Size = new Size(160, 80);

        _animationTimer = new System.Windows.Forms.Timer { Interval = 16 };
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
                _currentAngle += diff * 0.25f;
            }
            this.Invalidate();
        };
    }

    private Color GetStatusColor()
    {
        if (_currentAngle < MinIdeal - 15 || _currentAngle > MaxIdeal + 15)
            return AppTheme.StatusRed;
        if (_currentAngle < MinIdeal || _currentAngle > MaxIdeal)
            return AppTheme.StatusYellow;
        return AppTheme.StatusGreen;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        int w = this.Width;
        int h = this.Height;
        var statusColor = GetStatusColor();

        // ── خلفية البطاقة ──
        var cardRect = new Rectangle(1, 1, w - 2, h - 2);
        using (var bgBrush = new SolidBrush(AppTheme.Surface))
            AppTheme.FillRoundedRectangle(g, bgBrush, cardRect, AppTheme.RadiusMD);

        // شريط علوي
        var topBar = new Rectangle(1, 1, w - 2, 4);
        using (var barBrush = new SolidBrush(statusColor))
            AppTheme.FillRoundedRectangle(g, barBrush, topBar, 2);

        using (var borderPen = new Pen(AppTheme.Border, 1f))
            AppTheme.DrawRoundedRectangle(g, borderPen, cardRect, AppTheme.RadiusMD);

        string nameText = _arabicNames.ContainsKey(JointName) ? _arabicNames[JointName] : JointName.ToString();
        using var nameFont = AppTheme.GetFont(9f);
        var nameSize = g.MeasureString(nameText, nameFont);

        // إذا كان الارتفاع صغيراً (أقل من 90)، نرسم بتصميم أفقي مدمج
        if (h < 90)
        {
            // ── القوس على اليمين ──
            int arcH = h - 20;
            int arcW = arcH;
            int arcX = w - arcW - 10;
            int arcY = 12;
            var arcRect = new Rectangle(arcX, arcY, arcW, arcH);

            using var bgPen = new Pen(Color.FromArgb(30, AppTheme.TextSecondary), 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(bgPen, arcRect, 90, 360); // دائرة كاملة كخلفية

            float sweepAngle = Math.Clamp((_currentAngle / 180f) * 360f, 0f, 360f); // من 0 ل 360
            if (sweepAngle > 0)
            {
                using var valPen = new Pen(statusColor, 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawArc(valPen, arcRect, 90, sweepAngle);
            }

            // ── النصوص على اليسار ──
            int textX = 10;
            
            // اسم المفصل
            g.DrawString(nameText, nameFont, new SolidBrush(AppTheme.TextSecondary), textX, 20);

            // القيمة
            string valueText = $"{Math.Round(_currentAngle, 0)}°";
            using var valueFont = AppTheme.GetFont(14f, FontStyle.Bold);
            var valueSize = g.MeasureString(valueText, valueFont);
            using var valueBrush = new SolidBrush(AppTheme.TextPrimary);
            g.DrawString(valueText, valueFont, valueBrush, textX, 40);
        }
        else
        {
            // ── التصميم العمودي الأصلي ──
            int arcMargin = 15;
            int arcW = w - arcMargin * 2;
            int arcH = arcW; 
            int arcX = arcMargin;
            int arcY = 10;
            var arcRect = new Rectangle(arcX, arcY, arcW, arcH);

            using var bgPen = new Pen(Color.FromArgb(30, AppTheme.TextSecondary), 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(bgPen, arcRect, 180, 180);

            float sweepAngle = Math.Clamp((_currentAngle / 180f) * 180f, 0f, 180f);
            if (sweepAngle > 0)
            {
                using var valPen = new Pen(statusColor, 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawArc(valPen, arcRect, 180, sweepAngle);
            }

            int arcCenterX = arcX + arcW / 2;
            int arcCenterY = arcY + arcH / 2 + 4; 

            // رسم القيمة داخل القوس
            string valueText = $"{Math.Round(_currentAngle, 0)}°";
            using var valueFont = AppTheme.GetFont(12f, FontStyle.Bold);
            var valueSize = g.MeasureString(valueText, valueFont);
            using var valueBrush = new SolidBrush(AppTheme.TextPrimary);
            g.DrawString(valueText, valueFont, valueBrush, arcCenterX - valueSize.Width / 2, arcCenterY - valueSize.Height / 2 - 2);

            // رسم اسم المفصل تحت القوس
            using var nameBrush = new SolidBrush(AppTheme.TextSecondary);
            g.DrawString(nameText, nameFont, nameBrush, (w - nameSize.Width) / 2, arcY + arcH / 2 + 15);
        }
    }
}
