using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.Forms;


public partial class MainForm : Form
{
    private readonly IAuthService? _authService;
    private readonly IServiceProvider? _serviceProvider;
    private Form? _activeForm;
    private Button? _activeNavButton;

    public MainForm()
    {
        InitializeComponent();
    }

    public MainForm(IAuthService authService, IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _authService = authService;
        _serviceProvider = serviceProvider;
        
        ApplyTheme();
        SetupCustomUI();
    }

    private void SetupCustomUI()
    {
        // Setup Avatar Circle
        lblUserAvatar.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(AppTheme.PrimaryContainer);
            g.FillEllipse(brush, 0, 0, lblUserAvatar.Width - 1, lblUserAvatar.Height - 1);
            
            var text = lblUserAvatar.Text;
            var font = AppTheme.FontBold(AppTheme.FontSizeSM);
            var size = g.MeasureString(text, font);
            using var textBrush = new SolidBrush(AppTheme.OnPrimary);
            g.DrawString(text, font, textBrush, 
                (lblUserAvatar.Width - size.Width) / 2, 
                (lblUserAvatar.Height - size.Height) / 2);
        };
        lblUserAvatar.Text = ""; // Trigger paint with empty text to clear default drawing, handled in load
    }

    private void ApplyTheme()
    {
        // Base form
        this.BackColor = AppTheme.Background;
        this.ForeColor = AppTheme.TextPrimary;
        
        // Header
        pnlHeader.BackColor = AppTheme.SurfaceContainer;
        lblAppName.ForeColor = AppTheme.Primary;
        lblAppName.Font = AppTheme.FontHeadline();
        lblUser.ForeColor = AppTheme.OnSurface;
        lblUser.Font = AppTheme.FontSmall();

        // Sidebar
        pnlSidebar.BackColor = AppTheme.SurfaceContainerLow;
        lblSidebarTitle.ForeColor = AppTheme.OnSurface;
        lblSidebarTitle.Font = AppTheme.FontSubheading();
        //lblSidebarVersion.ForeColor = AppTheme.OnSurfaceVariant;
        //lblSidebarVersion.Font = AppTheme.FontCaption();

        // Status Bar
        pnlStatus.BackColor = AppTheme.SurfaceContainerLowest;
        foreach (Control c in pnlStatus.Controls)
        {
            if (c is Label lbl)
            {
                lbl.ForeColor = AppTheme.OnSurfaceVariant;
                lbl.Font = AppTheme.FontSmall();
            }
        }
        lblStatusCamera.ForeColor = AppTheme.Secondary; // Connected = Green
        lblStatusServer.ForeColor = AppTheme.Secondary; // Online = Green

        // Navigation Buttons
        Button[] navBtns = { btnDashboard, btnAnalysis, btnVideoAnalysis, btnCalibration, btnReports, btnSettings };
        foreach (var btn in navBtns)
        {
            AppTheme.ApplyNavButton(btn, false);
            btn.Paint += NavButton_Paint;
        }

        // Content Panel
        pnlContent.BackColor = AppTheme.Background;
    }
    
    private void NavButton_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Button btn && btn == _activeNavButton)
        {
            // Draw active indicator (left border)
            using var brush = new SolidBrush(AppTheme.Secondary);
            e.Graphics.FillRectangle(brush, 0, 4, 4, btn.Height - 8);
        }
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        if (_authService is null)
        {
            lblUser.Text = "Guest\nRead-only";
            lblUserAvatar.Text = "G";
        }
        else if (_authService.CurrentUser != null)
        {
            lblUser.Text = $"{_authService.CurrentUser.FullName}\nActive";
            lblUserAvatar.Text = GetInitials(_authService.CurrentUser.FullName);
        }

        // Set Dashboard as active initially
        SetActiveNavButton(btnDashboard);
        LoadForm<DashboardForm>();
    }

    private string GetInitials(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "U";
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpper();
        return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
    }

    private void btnNav_Click(object? sender, EventArgs e)
    {
        if (sender is not Button clickedBtn) return;

        SetActiveNavButton(clickedBtn);

        if (clickedBtn == btnDashboard)          LoadForm<DashboardForm>();
        else if (clickedBtn == btnAnalysis)      LoadForm<AnalysisForm>();
        else if (clickedBtn == btnVideoAnalysis) LoadForm<VideoAnalysisForm>();
        else if (clickedBtn == btnCalibration)   LoadForm<CalibrationForm>();
        else if (clickedBtn == btnReports)       LoadForm<ReportsForm>();
        else if (clickedBtn == btnSettings)
        {
            using var form = _serviceProvider?.GetRequiredService<SettingsForm>();
            if (form != null)
            {
                form.ShowDialog(this);
                // After settings close, reload the active form to apply any changes
                // SetActiveNavButton back to previous if needed, but here Settings isn't a main content form in the old code
                // Let's check if Settings should be docked or dialog. In the old code it was ShowDialog.
                // If it's dialog, we shouldn't keep btnSettings as active.
                // Wait, the mockup shows Settings as a full page.
                // I will load it into pnlContent.
            }
            // For now, load into content panel if possible, else just ShowDialog.
            // Let's load it into pnlContent like the others.
            LoadForm<SettingsForm>();
        }
    }

    private void SetActiveNavButton(Button btn)
    {
        if (_activeNavButton != null)
        {
            AppTheme.ApplyNavButton(_activeNavButton, false);
        }
        
        _activeNavButton = btn;
        AppTheme.ApplyNavButton(_activeNavButton, true);
    }

    private void LoadForm<T>() where T : Form
    {
        if (_serviceProvider is null) return;
        if (_activeForm is T) return;

        try
        {
            var form = _serviceProvider.GetRequiredService<T>();
            
            if (_activeForm != null && !_activeForm.IsDisposed)
            {
                _activeForm.Close();
                _activeForm.Dispose();
            }

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            // Ensure the child form's background matches the content panel
            form.BackColor = AppTheme.Background;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(form);
            form.Show();
            _activeForm = form;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load the requested screen:\n{ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        var result = MessageBox.Show(
            "Are you sure you want to log out?",
            "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            _authService?.Logout();
            this.Close();
        }
    }
}
