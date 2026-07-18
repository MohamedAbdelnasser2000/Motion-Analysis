using System.Drawing;
using System.Windows.Forms;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls.Notifications;

public enum ToastType
{
    Info,
    Success,
    Warning,
    Error
}

public class ToastNotification : Form
{
    private readonly Label _lblMessage;
    private readonly System.Windows.Forms.Timer _timer;
    private int _lifeTimeTicks = 0;
    private readonly int _maxLifeTimeTicks = 30; // 30 * 100ms = 3 seconds

    public ToastNotification(string message, ToastType type)
    {
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.Manual;
        this.ShowInTaskbar = false;
        this.TopMost = true;
        this.Size = new Size(300, 50);
        this.BackColor = GetBackColor(type);
        this.Opacity = 0.9;

        _lblMessage = new Label
        {
            Text = message,
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        this.Controls.Add(_lblMessage);

        _timer = new System.Windows.Forms.Timer { Interval = 100 };
        _timer.Tick += Timer_Tick;
    }

    public static void Show(string message, ToastType type, Form? parentForm = null)
    {
        var toast = new ToastNotification(message, type);
        
        if (parentForm != null)
        {
            // Position at bottom right of the parent form
            toast.Location = new Point(
                parentForm.Location.X + parentForm.Width - toast.Width - 20,
                parentForm.Location.Y + parentForm.Height - toast.Height - 20
            );
        }
        else
        {
            // Position at bottom right of primary screen
            var screen = Screen.PrimaryScreen?.WorkingArea ?? SystemInformation.WorkingArea;
            toast.Location = new Point(screen.Width - toast.Width - 20, screen.Height - toast.Height - 20);
        }

        toast.Show();
        toast._timer.Start();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        _lifeTimeTicks++;

        if (_lifeTimeTicks > _maxLifeTimeTicks)
        {
            this.Opacity -= 0.1;
            if (this.Opacity <= 0)
            {
                _timer.Stop();
                this.Close();
            }
        }
    }

    private Color GetBackColor(ToastType type)
    {
        return type switch
        {
            ToastType.Success => Color.FromArgb(40, 167, 69),
            ToastType.Error => Color.FromArgb(220, 53, 69),
            ToastType.Warning => Color.FromArgb(255, 193, 7),
            _ => AppTheme.Primary, // Info
        };
    }
}
