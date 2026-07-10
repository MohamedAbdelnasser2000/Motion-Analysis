using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.Forms;

[DesignerCategory("Code")]
public partial class MainForm : Form
{
    private readonly IAuthService _authService;
    private readonly IServiceProvider _serviceProvider;
    private Form? _activeForm;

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
        SetupMenusAndToolbars();
    }

    private void SetupMenusAndToolbars()
    {
        // إعداد شريط القوائم
        var fileMenu = new ToolStripMenuItem("ملف (&F)");
        fileMenu.DropDownItems.Add(new ToolStripMenuItem("جديد", null, null, Keys.Control | Keys.N));
        fileMenu.DropDownItems.Add(new ToolStripMenuItem("فتح...", null, null, Keys.Control | Keys.O));
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add(new ToolStripMenuItem("حفظ", null, null, Keys.Control | Keys.S));
        fileMenu.DropDownItems.Add(new ToolStripMenuItem("تصدير...", null, null, Keys.Control | Keys.E));
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add(new ToolStripMenuItem("خروج", null, (s, e) => this.Close(), Keys.Alt | Keys.F4));

        var editMenu = new ToolStripMenuItem("تحرير (&E)");
        var viewMenu = new ToolStripMenuItem("عرض (&V)");
        var toolsMenu = new ToolStripMenuItem("أدوات (&T)");
        var helpMenu = new ToolStripMenuItem("مساعدة (&H)");

        menuStrip1.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu, viewMenu, toolsMenu, helpMenu });
        menuStrip1.BackColor = AppTheme.PrimaryLight;
        menuStrip1.ForeColor = AppTheme.TextLight;

        // إعداد شريط الأدوات
        toolStrip1.Items.Add(new ToolStripButton("جديد", null, null, "NewToolStripButton") { DisplayStyle = ToolStripItemDisplayStyle.Text });
        toolStrip1.Items.Add(new ToolStripButton("فتح", null, null, "OpenToolStripButton") { DisplayStyle = ToolStripItemDisplayStyle.Text });
        toolStrip1.Items.Add(new ToolStripButton("حفظ", null, null, "SaveToolStripButton") { DisplayStyle = ToolStripItemDisplayStyle.Text });
        toolStrip1.Items.Add(new ToolStripSeparator());
        toolStrip1.Items.Add(new ToolStripButton("أدوات التحليل", null, null, "ToolsToolStripButton") { DisplayStyle = ToolStripItemDisplayStyle.Text });
        
        toolStrip1.BackColor = AppTheme.Background;
        toolStrip1.ForeColor = AppTheme.TextLight;

        // إعداد شريط الحالة
        statusStrip1.BackColor = AppTheme.Primary;
        statusStrip1.ForeColor = AppTheme.TextLight;
    }

    private void ApplyTheme()
    {
        this.BackColor = AppTheme.Background;
        pnlSidebar.BackColor = AppTheme.Primary;
        lblUser.ForeColor = AppTheme.TextLight;
        lblUser.Font = AppTheme.GetFont(12, FontStyle.Bold);
        lblVersion.ForeColor = AppTheme.TextLight;
        
        Button[] navBtns = { btnDashboard, btnAnalysis, btnVideoAnalysis, btnCalibration, btnReports, btnAthletes, btnLogout };
        foreach (var btn in navBtns)
        {
            btn.BackColor = AppTheme.PrimaryLight;
            btn.ForeColor = AppTheme.TextLight;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = AppTheme.GetFont(11, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }
        
        btnLogout.BackColor = AppTheme.StatusRed; // تمييز زر تسجيل الخروج
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        if (_authService.CurrentUser != null)
        {
            lblUser.Text = $"مرحباً، {_authService.CurrentUser.FullName}";
        }
        
        // التحميل الافتراضي للوحة التحكم
        LoadForm<DashboardForm>();
    }

    private void btnNav_Click(object? sender, EventArgs e)
    {
        if (sender == btnDashboard)    LoadForm<DashboardForm>();
        else if (sender == btnAnalysis)      LoadForm<AnalysisForm>();
        else if (sender == btnVideoAnalysis) LoadForm<VideoAnalysisForm>();
        else if (sender == btnCalibration)   LoadForm<CalibrationForm>();
        else if (sender == btnReports)       LoadForm<ReportsForm>();
        else if (sender == btnAthletes)      LoadForm<AthleteForm>();
    }

    private void LoadForm<T>() where T : Form
    {
        // منع إعادة تحميل نفس النافذة المفتوحة
        if (_activeForm is T) return; 

        _activeForm?.Close();
        _activeForm?.Dispose();

        var form = _serviceProvider.GetRequiredService<T>();
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        
        pnlContent.Controls.Clear();
        pnlContent.Controls.Add(form);
        form.Show();
        _activeForm = form;
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        _authService.Logout();
        this.Close(); 
    }
}
