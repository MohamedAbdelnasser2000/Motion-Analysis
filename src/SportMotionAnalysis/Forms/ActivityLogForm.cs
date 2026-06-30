using System;
using System.Drawing;
using System.Windows.Forms;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.Forms;

public class ActivityLogForm : Form
{
    private readonly ListBox _lstLog;
    private readonly Button _btnClear;

    public ActivityLogForm()
    {
        this.Text = "سجل النشاطات (Activity Log)";
        this.Size = new Size(600, 400);
        this.StartPosition = FormStartPosition.CenterParent;

        _lstLog = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10),
            FormattingEnabled = true
        };
        this.Controls.Add(_lstLog);

        var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 40 };
        _btnClear = new Button
        {
            Text = "مسح السجل",
            Dock = DockStyle.Right,
            Width = 100
        };
        _btnClear.Click += (s, e) => _lstLog.Items.Clear();
        pnlBottom.Controls.Add(_btnClear);
        
        this.Controls.Add(pnlBottom);

        AppTheme.ApplyToForm(this);
    }

    public void AddLog(string message, string level = "INFO")
    {
        if (this.InvokeRequired)
        {
            this.Invoke(new Action(() => AddLog(message, level)));
            return;
        }

        string time = DateTime.Now.ToString("HH:mm:ss");
        _lstLog.Items.Add($"[{time}] [{level}] {message}");
        
        // Auto-scroll
        _lstLog.TopIndex = _lstLog.Items.Count - 1;
    }
}
