using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

public class AnglePanelControl : UserControl
{
    private Dictionary<JointName, AngleGaugeControl> _gauges = new();
    private FlowLayoutPanel _flowPanel;

    public AnglePanelControl()
    {
        this.BackColor = AppTheme.Surface;
        
        _flowPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            Padding = new Padding(10)
        };

        var joints = Enum.GetValues<JointName>();
        foreach (var joint in joints)
        {
            var gauge = new AngleGaugeControl { JointName = joint, Margin = new Padding(10) };
            _gauges[joint] = gauge;
            _flowPanel.Controls.Add(gauge);
        }

        this.Controls.Add(_flowPanel);
    }

    /// <summary>
    /// التحديث الحي لزوايا جميع العدادات بناءً على قاموس الزوايا
    /// </summary>
    public void UpdateAngles(Dictionary<string, float> angles)
    {
        foreach (var kvp in angles)
        {
            if (Enum.TryParse<JointName>(kvp.Key, true, out var jointName))
            {
                if (_gauges.TryGetValue(jointName, out var gauge))
                {
                    gauge.CurrentAngle = kvp.Value;
                }
            }
        }
    }
}
