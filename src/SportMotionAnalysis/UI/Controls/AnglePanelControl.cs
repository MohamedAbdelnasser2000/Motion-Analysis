using System.Drawing;
using System.Drawing.Drawing2D;
using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

/// <summary>
/// لوحة الزوايا المفصلية: تعرض العدادات في شبكة 2-عمود مع رأس قسم احترافي
/// </summary>
public class AnglePanelControl : UserControl
{
    private Dictionary<JointName, AngleGaugeControl> _gauges = new();
    private Panel _headerPanel;
    private Label _lblTitle;
    private Label _lblActiveCount;
    private FlowLayoutPanel _flowPanel;
    private int _activeJoints = 0;

    /// <summary>
    /// خريطة تحويل المفاتيح القادمة من Python إلى قيم JointName.
    /// Python ترسل: "LeftElbow", "RightKnee" ...
    /// C# Enum هو: ElbowLeft, KneeRight ...
    /// </summary>
    private static readonly Dictionary<string, JointName> _keyMap = new(StringComparer.OrdinalIgnoreCase)
    {
        // Python key          → JointName enum
        { "LeftElbow",        JointName.ElbowLeft    },
        { "RightElbow",       JointName.ElbowRight   },
        { "LeftShoulder",     JointName.ShoulderLeft },
        { "RightShoulder",    JointName.ShoulderRight},
        { "LeftHip",          JointName.HipLeft      },
        { "RightHip",         JointName.HipRight     },
        { "LeftKnee",         JointName.KneeLeft     },
        { "RightKnee",        JointName.KneeRight    },
        { "LeftAnkle",        JointName.AnkleLeft    },
        { "RightAnkle",       JointName.AnkleRight   },
        // احتياطي — في حال تُرسل الأسماء بالترتيب العكسي (C# style)
        { "ElbowLeft",        JointName.ElbowLeft    },
        { "ElbowRight",       JointName.ElbowRight   },
        { "ShoulderLeft",     JointName.ShoulderLeft },
        { "ShoulderRight",    JointName.ShoulderRight},
        { "HipLeft",          JointName.HipLeft      },
        { "HipRight",         JointName.HipRight     },
        { "KneeLeft",         JointName.KneeLeft     },
        { "KneeRight",        JointName.KneeRight    },
        { "AnkleLeft",        JointName.AnkleLeft    },
        { "AnkleRight",       JointName.AnkleRight   },
    };

    public AnglePanelControl()
    {
        this.BackColor = AppTheme.Background;
        this.DoubleBuffered = true;

        // ── رأس اللوحة ──
        _headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 44,
            BackColor = AppTheme.Primary,
            Padding = new Padding(12, 0, 12, 0)
        };

        _lblTitle = new Label
        {
            Text = "🦴 الزوايا المفصلية",
            ForeColor = Color.White,
            Font = AppTheme.GetFont(10f, FontStyle.Bold),
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight
        };

        _lblActiveCount = new Label
        {
            Text = "0 نشط",
            ForeColor = Color.FromArgb(180, 255, 255, 255),
            Font = AppTheme.GetFont(8.5f),
            AutoSize = false,
            Width = 55,
            Dock = DockStyle.Left,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _headerPanel.Controls.Add(_lblTitle);
        _headerPanel.Controls.Add(_lblActiveCount);

        // ── شبكة العدادات ──
        _flowPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(8, 8, 8, 8),
            BackColor = AppTheme.Background
        };

        // إنشاء العدادات لجميع المفاصل المعرّفة في enum
        var joints = Enum.GetValues<JointName>();
        foreach (var joint in joints)
        {
            var gauge = new AngleGaugeControl
            {
                JointName = joint,
                Size = new Size(95, 95),
                Margin = new Padding(4)
            };
            _gauges[joint] = gauge;
            _flowPanel.Controls.Add(gauge);
        }

        this.Controls.Add(_flowPanel);
        this.Controls.Add(_headerPanel);
    }

    /// <summary>
    /// التحديث الحي لزوايا جميع العدادات.
    /// يدعم مفاتيح Python (LeftElbow, RightKnee...)
    /// ومفاتيح C# (ElbowLeft, KneeRight...) بالتساوي.
    /// </summary>
    public void UpdateAngles(Dictionary<string, float> angles)
    {
        int count = 0;
        foreach (var kvp in angles)
        {
            // جرب الخريطة الصريحة أولاً (Python-style و C#-style)
            if (_keyMap.TryGetValue(kvp.Key, out var jointName))
            {
                if (_gauges.TryGetValue(jointName, out var gauge))
                {
                    gauge.CurrentAngle = kvp.Value;
                    count++;
                }
            }
            // احتياطي: حاول parse مباشر من اسم الـ enum
            else if (Enum.TryParse<JointName>(kvp.Key, true, out var parsed))
            {
                if (_gauges.TryGetValue(parsed, out var gauge))
                {
                    gauge.CurrentAngle = kvp.Value;
                    count++;
                }
            }
        }

        if (_activeJoints != count)
        {
            _activeJoints = count;
            _lblActiveCount.Text = $"{count} نشط";
        }
    }
}
