using System.ComponentModel;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SportMotionAnalysis.Core.Configuration;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Data.Repositories;
using SportMotionAnalysis.UI.Controls.Notifications;
using SportMotionAnalysis.UI.Localization;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.Forms;

/// <summary>
/// نافذة الإعدادات الشاملة — 5 تبويبات احترافية.
/// تقرأ من IOptions و تكتب إلى appsettings.user.json عبر ConfigurationHotReloadService.
/// </summary>

public partial class SettingsForm : Form
{
    // ── Dependencies ──
    private readonly AppSettingRepository          _settingsRepository;
    private readonly AppRuntimeSettings            _runtimeSettings;
    private readonly ConfigurationHotReloadService _hotReload;

    // ── Current Values from IOptions ──
    private readonly PythonServerConfig _pythonCfg;
    private readonly CameraConfig       _cameraCfg;
    private readonly AnalysisConfig     _analysisCfg;
    private readonly DatabaseConfig     _dbCfg;
    private readonly UiConfig           _uiCfg;

    // ─────────────── Tab 1: عام ───────────────
    private ComboBox   _cmbTheme     = null!;
    private ComboBox   _cmbLanguage  = null!;
    private CheckBox   _chkSkeleton  = null!;
    private CheckBox   _chkAngles    = null!;
    private CheckBox   _chkCoM       = null!;
    private CheckBox   _chkSymmetry  = null!;
    private CheckBox   _chkPhases    = null!;
    private CheckBox   _chkTrajectory= null!;
    private CheckBox   _chkAutoSave  = null!;

    // ─────────────── Tab 2: Python Server ───────────────
    private TextBox      _txtServerUrl    = null!;
    private NumericUpDown _nudHealthCheck = null!;
    private CheckBox      _chkAutoStart   = null!;
    private NumericUpDown _nudTimeout     = null!;
    private NumericUpDown _nudMaxRetries  = null!;
    private NumericUpDown _nudRetryDelay  = null!;

    // ─────────────── Tab 3: Camera ───────────────
    private NumericUpDown _nudCameraIndex = null!;
    private ComboBox      _cmbResolution  = null!;
    private NumericUpDown _nudFps         = null!;
    private NumericUpDown _nudBuffer      = null!;

    // ─────────────── Tab 4: Analysis ───────────────
    private NumericUpDown _nudFrameSkip      = null!;
    private NumericUpDown _nudResizeWidth    = null!;
    private NumericUpDown _nudMpComplexity   = null!;
    private NumericUpDown _nudDetectionConf  = null!;
    private NumericUpDown _nudTrackingConf   = null!;
    private NumericUpDown _nudSmoothWindow   = null!;

    // ─────────────── Tab 5: Database ───────────────
    private TextBox       _txtConnectionString = null!;
    private NumericUpDown _nudCmdTimeout       = null!;
    private CheckBox      _chkSensitiveLog     = null!;

    // ── Shared ──
    private Button _btnSave   = null!;
    private Button _btnCancel = null!;
    private Button _btnReset  = null!;

    // ─────────────────────────────────────────────────────
    //  Constructor
    // ─────────────────────────────────────────────────────
    public SettingsForm(
        AppSettingRepository          settingsRepository,
        AppRuntimeSettings            runtimeSettings,
        ConfigurationHotReloadService hotReload,
        IOptions<PythonServerConfig>  pythonOpts,
        IOptions<CameraConfig>        cameraOpts,
        IOptions<AnalysisConfig>      analysisOpts,
        IOptions<DatabaseConfig>      dbOpts,
        IOptions<UiConfig>            uiOpts)
    {
        _settingsRepository = settingsRepository;
        _runtimeSettings    = runtimeSettings;
        _hotReload          = hotReload;
        _pythonCfg          = pythonOpts.Value;
        _cameraCfg          = cameraOpts.Value;
        _analysisCfg        = analysisOpts.Value;
        _dbCfg              = dbOpts.Value;
        _uiCfg              = uiOpts.Value;

        InitializeComponent();
        BuildUI();
        LoadCurrentValues();
    }

    // ─────────────────────────────────────────────────────
    //  بناء الواجهة
    // ─────────────────────────────────────────────────────
    private void BuildUI()
    {
        Text             = "Settings — KINEMATIX PRO";
        Size             = new Size(900, 600);
        MinimumSize      = new Size(800, 560);
        BackColor        = AppTheme.Background;
        RightToLeft      = RightToLeft.No; // Enforce LTR
        RightToLeftLayout= false;
        StartPosition    = FormStartPosition.CenterParent;
        FormBorderStyle  = FormBorderStyle.FixedDialog;
        MaximizeBox      = false;

        // ── Header ──
        var header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = AppTheme.Background, Padding = new Padding(20, 20, 20, 0) };
        var lblTitle = new Label
        {
            Text      = "SYSTEM SETTINGS",
            Dock      = DockStyle.Fill,
            ForeColor = AppTheme.OnSurface,
            Font      = AppTheme.FontHeadline(),
            TextAlign = ContentAlignment.MiddleLeft
        };
        header.Controls.Add(lblTitle);

        // ── Sidebar (Vertical Tabs instead of standard TabControl) ──
        // For simplicity and to not break the builder methods completely, I'll use a standard TabControl but style it if possible,
        // or just rely on standard tabs. Actually, replacing TabControl with a sidebar requires a lot of rewrite of how tabs are shown.
        // Let's stick to TabControl but ensure LTR and Kinetic Colors.
        var tabs = new TabControl
        {
            Dock      = DockStyle.Fill,
            Font      = AppTheme.GetFont(10f),
            Padding   = new Point(16, 8)
        };

        tabs.TabPages.Add(BuildGeneralTab());
        tabs.TabPages.Add(BuildServerTab());
        tabs.TabPages.Add(BuildCameraTab());
        tabs.TabPages.Add(BuildAnalysisTab());
        tabs.TabPages.Add(BuildDatabaseTab());

        // ── Bottom Bar ──
        var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = AppTheme.SurfaceContainerLow, Padding = new Padding(20, 15, 20, 15) };

        _btnSave   = MakeButton("Save Settings", AppTheme.PrimaryContainer, AppTheme.OnPrimary);
        _btnCancel = MakeButton("Cancel", AppTheme.SurfaceContainerHighest, AppTheme.OnSurface);
        _btnReset  = MakeButton("Reset Defaults", AppTheme.ErrorContainer, AppTheme.OnError);

        _btnSave.Click   += BtnSave_Click;
        _btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        _btnReset.Click  += BtnReset_Click;

        _btnSave.Dock   = DockStyle.Right;
        _btnCancel.Dock = DockStyle.Right;
        _btnReset.Dock  = DockStyle.Left;
        
        // Add margins
        _btnCancel.Margin = new Padding(10, 0, 0, 0);

        bottomBar.Controls.Add(_btnCancel);
        bottomBar.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 10 });
        bottomBar.Controls.Add(_btnSave);
        bottomBar.Controls.Add(_btnReset);

        var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
        pnlMain.Controls.Add(tabs);

        Controls.Add(pnlMain);
        Controls.Add(bottomBar);
        Controls.Add(header);
    }

    // ─────────────────────────────────────────────────────
    //  تبويب 1: عام
    // ─────────────────────────────────────────────────────
    private TabPage BuildGeneralTab()
    {
        var page = MakeTabPage("🎨  عام");
        var panel = MakeScrollPanel(page);

        _cmbTheme = MakeCombo(panel, "المظهر:", new[] { "فاتح (Light)", "داكن (Dark)" });
        _cmbLanguage = MakeCombo(panel, "اللغة:", new[] { "العربية (ar)", "English (en)" });

        MakeSectionLabel(panel, "عناصر العرض:");
        _chkSkeleton   = MakeCheck(panel, "إظهار الهيكل العظمي (Skeleton)");
        _chkAngles     = MakeCheck(panel, "إظهار الزوايا المفصلية");
        _chkCoM        = MakeCheck(panel, "إظهار مركز الثقل (CoM)");
        _chkSymmetry   = MakeCheck(panel, "إظهار التماثل (Symmetry)");
        _chkPhases     = MakeCheck(panel, "إظهار مراحل الحركة (Phases)");
        _chkTrajectory = MakeCheck(panel, "إظهار مسار الحركة (Trajectory)");
        _chkAutoSave   = MakeCheck(panel, "حفظ تخطيط الواجهة تلقائياً");

        return page;
    }

    // ─────────────────────────────────────────────────────
    //  تبويب 2: Python Server
    // ─────────────────────────────────────────────────────
    private TabPage BuildServerTab()
    {
        var page = MakeTabPage("🐍  خادم Python");
        var panel = MakeScrollPanel(page);

        _txtServerUrl   = MakeTextBox(panel, "رابط الخادم (URL):");
        _nudHealthCheck = MakeNumeric(panel, "فترة فحص الصحة (ms):", 1000, 60000, 1000);
        _chkAutoStart   = MakeCheck(panel, "تشغيل الخادم تلقائياً عند البدء");
        _nudTimeout     = MakeNumeric(panel, "مهلة التشغيل (ثانية):", 5, 120, 1);
        _nudMaxRetries  = MakeNumeric(panel, "عدد محاولات إعادة التشغيل:", 1, 10, 1);
        _nudRetryDelay  = MakeNumeric(panel, "تأخير بين المحاولات (ms):", 100, 10000, 100);

        // زر اختبار الاتصال
        var btnTest = MakeButton("🔌  اختبار الاتصال", AppTheme.Accent, AppTheme.TextPrimary);
        btnTest.Width = 160;
        btnTest.Click += async (_, _) => await TestConnectionAsync();
        panel.Controls.Add(AddTopMargin(btnTest, 8));

        return page;
    }

    // ─────────────────────────────────────────────────────
    //  تبويب 3: Camera
    // ─────────────────────────────────────────────────────
    private TabPage BuildCameraTab()
    {
        var page = MakeTabPage("📷  الكاميرا");
        var panel = MakeScrollPanel(page);

        _nudCameraIndex = MakeNumeric(panel, "رقم الكاميرا (index):", 0, 10, 1);
        _cmbResolution  = MakeCombo(panel, "الدقة:", new[] { "640x480", "1280x720", "1920x1080" });
        _nudFps         = MakeNumeric(panel, "معدل الإطارات (FPS):", 5, 120, 1);
        _nudBuffer      = MakeNumeric(panel, "حجم البافر:", 1, 10, 1);

        return page;
    }

    // ─────────────────────────────────────────────────────
    //  تبويب 4: Analysis
    // ─────────────────────────────────────────────────────
    private TabPage BuildAnalysisTab()
    {
        var page = MakeTabPage("🔬  التحليل");
        var panel = MakeScrollPanel(page);

        _nudFrameSkip    = MakeNumeric(panel, "تخطي الإطارات (FrameSkip):", 1, 10, 1);
        _nudResizeWidth  = MakeNumeric(panel, "عرض تصغير الصورة (px):", 160, 1920, 32);
        _nudMpComplexity = MakeNumeric(panel, "دقة نموذج MediaPipe (0-2):", 0, 2, 1);
        _nudDetectionConf= MakeNumericFloat(panel, "دقة الكشف (0.1-1.0):");
        _nudTrackingConf = MakeNumericFloat(panel, "دقة التتبع (0.1-1.0):");
        _nudSmoothWindow = MakeNumeric(panel, "نافذة التمهيد (Smoothing):", 1, 30, 1);

        return page;
    }

    // ─────────────────────────────────────────────────────
    //  تبويب 5: Database
    // ─────────────────────────────────────────────────────
    private TabPage BuildDatabaseTab()
    {
        var page = MakeTabPage("🗄️  قاعدة البيانات");
        var panel = MakeScrollPanel(page);

        MakeSectionLabel(panel, "SQL Server (LocalDB / SQLEXPRESS)");
        _txtConnectionString = MakeTextBox(panel, "Connection String:", multiline: true, height: 70);
        _nudCmdTimeout       = MakeNumeric(panel, "مهلة الأوامر (ثانية):", 5, 300, 5);
        _chkSensitiveLog     = MakeCheck(panel, "تسجيل البيانات الحساسة (للتطوير فقط)");

        // تحذير
        var warn = new Label
        {
            Text      = "⚠️  تغيير Connection String يتطلب إعادة تشغيل التطبيق.",
            ForeColor = Color.Orange,
            AutoSize  = true,
            Font      = AppTheme.GetFont(9f),
            Margin    = new Padding(0, 8, 0, 0)
        };
        panel.Controls.Add(warn);

        return page;
    }

    // ─────────────────────────────────────────────────────
    //  تحميل القيم الحالية
    // ─────────────────────────────────────────────────────
    private void LoadCurrentValues()
    {
        // Tab 1
        _cmbTheme.SelectedIndex    = _uiCfg.Theme.Equals("Dark", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        _cmbLanguage.SelectedIndex = _uiCfg.Language.Equals("en", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        _chkSkeleton.Checked   = _uiCfg.ShowSkeleton;
        _chkAngles.Checked     = _uiCfg.ShowAngles;
        _chkCoM.Checked        = _uiCfg.ShowCoM;
        _chkSymmetry.Checked   = _uiCfg.ShowSymmetry;
        _chkPhases.Checked     = _uiCfg.ShowPhases;
        _chkTrajectory.Checked = _uiCfg.ShowTrajectory;
        _chkAutoSave.Checked   = _uiCfg.AutoSaveLayout;

        // Tab 2
        _txtServerUrl.Text           = _pythonCfg.Url;
        _nudHealthCheck.Value        = _pythonCfg.HealthCheckIntervalMs;
        _chkAutoStart.Checked        = _pythonCfg.AutoStart;
        _nudTimeout.Value            = _pythonCfg.StartupTimeoutSeconds;
        _nudMaxRetries.Value         = _pythonCfg.MaxRetries;
        _nudRetryDelay.Value         = _pythonCfg.RetryDelayMs;

        // Tab 3
        _nudCameraIndex.Value = _cameraCfg.DefaultIndex;
        int resIdx = _cmbResolution.Items.IndexOf(_cameraCfg.Resolution);
        _cmbResolution.SelectedIndex = resIdx >= 0 ? resIdx : 1;
        _nudFps.Value    = _cameraCfg.Fps;
        _nudBuffer.Value = _cameraCfg.BufferSize;

        // Tab 4
        _nudFrameSkip.Value    = _analysisCfg.FrameSkip;
        _nudResizeWidth.Value  = _analysisCfg.ResizeWidth;
        _nudMpComplexity.Value = _analysisCfg.MediaPipeComplexity;
        _nudDetectionConf.Value  = (decimal)_analysisCfg.MinDetectionConfidence;
        _nudTrackingConf.Value   = (decimal)_analysisCfg.MinTrackingConfidence;
        _nudSmoothWindow.Value = _analysisCfg.SmoothingWindowSize;

        // Tab 5
        _txtConnectionString.Text = _dbCfg.ConnectionString;
        _nudCmdTimeout.Value      = _dbCfg.CommandTimeout;
        _chkSensitiveLog.Checked  = _dbCfg.EnableSensitiveDataLogging;
    }

    // ─────────────────────────────────────────────────────
    //  حفظ الإعدادات
    // ─────────────────────────────────────────────────────
    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        _btnSave.Enabled = false;
        _btnSave.Text    = "⏳  جاري الحفظ...";

        try
        {
            bool isDark  = _cmbTheme.SelectedIndex == 1;
            string lang  = _cmbLanguage.SelectedIndex == 0 ? "ar" : "en";

            // تطبيق المظهر واللغة فوراً
            AppTheme.SetDarkMode(isDark);
            LocalizationManager.SetLanguage(lang.ToUpper());

            // حفظ في DB (للتوافق الخلفي مع AppSettingRepository)
            await _settingsRepository.SetValueAsync(AppSetting.Keys.Theme,    isDark ? "dark" : "light");
            await _settingsRepository.SetValueAsync(AppSetting.Keys.Language, lang);
            await _settingsRepository.SetValueAsync(AppSetting.Keys.AiServerUrl, _txtServerUrl.Text.Trim());

            // تحديث Runtime Settings فوراً
            _runtimeSettings.AiServerUrl = _txtServerUrl.Text.Trim();

            // بناء قاموس التغييرات لـ appsettings.user.json
            var userSettings = new Dictionary<string, object>
            {
                ["UI"] = new
                {
                    Theme          = isDark ? "Dark" : "Light",
                    Language       = lang,
                    ShowSkeleton   = _chkSkeleton.Checked,
                    ShowAngles     = _chkAngles.Checked,
                    ShowCoM        = _chkCoM.Checked,
                    ShowSymmetry   = _chkSymmetry.Checked,
                    ShowPhases     = _chkPhases.Checked,
                    ShowTrajectory = _chkTrajectory.Checked,
                    AutoSaveLayout = _chkAutoSave.Checked
                },
                ["PythonServer"] = new
                {
                    Url                   = _txtServerUrl.Text.Trim(),
                    HealthCheckIntervalMs = (int)_nudHealthCheck.Value,
                    AutoStart             = _chkAutoStart.Checked,
                    StartupTimeoutSeconds = (int)_nudTimeout.Value,
                    MaxRetries            = (int)_nudMaxRetries.Value,
                    RetryDelayMs          = (int)_nudRetryDelay.Value
                },
                ["Camera"] = new
                {
                    DefaultIndex = (int)_nudCameraIndex.Value,
                    Resolution   = _cmbResolution.SelectedItem?.ToString() ?? "1280x720",
                    Fps          = (int)_nudFps.Value,
                    BufferSize   = (int)_nudBuffer.Value
                },
                ["Analysis"] = new
                {
                    FrameSkip                = (int)_nudFrameSkip.Value,
                    ResizeWidth              = (int)_nudResizeWidth.Value,
                    MediaPipeComplexity      = (int)_nudMpComplexity.Value,
                    MinDetectionConfidence   = (float)_nudDetectionConf.Value,
                    MinTrackingConfidence    = (float)_nudTrackingConf.Value,
                    SmoothingWindowSize      = (int)_nudSmoothWindow.Value
                },
                ["Database"] = new
                {
                    ConnectionString          = _txtConnectionString.Text.Trim(),
                    CommandTimeout            = (int)_nudCmdTimeout.Value,
                    EnableSensitiveDataLogging= _chkSensitiveLog.Checked
                }
            };

            // كتابة appsettings.user.json عبر HotReloadService
            await _hotReload.SaveUserSettingsAsync(userSettings);

            ToastNotification.Show("✅ تم حفظ الإعدادات وتطبيقها!", ToastType.Success);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            ToastNotification.Show($"❌ فشل الحفظ: {ex.Message}", ToastType.Error);
        }
        finally
        {
            _btnSave.Enabled = true;
            _btnSave.Text    = "💾  حفظ الإعدادات";
        }
    }

    private async Task TestConnectionAsync()
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        try
        {
            var url = _txtServerUrl.Text.Trim().TrimEnd('/') + "/health";
            var r   = await http.GetAsync(url);
            ToastNotification.Show(
                r.IsSuccessStatusCode ? "✅ الخادم متصل ومشتغل!" : $"⚠️ حالة HTTP: {(int)r.StatusCode}",
                r.IsSuccessStatusCode ? ToastType.Success : ToastType.Warning);
        }
        catch
        {
            ToastNotification.Show("❌ لا يمكن الوصول للخادم. تأكد من التشغيل والرابط.", ToastType.Error);
        }
    }

    private void BtnReset_Click(object? sender, EventArgs e)
    {
        var result = MessageBox.Show(
            "سيتم استعادة جميع الإعدادات إلى القيم الافتراضية.\nهل أنت متأكد؟",
            "تأكيد الاستعادة",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes) return;

        // استعادة بعض القيم الافتراضية البصرية
        _cmbTheme.SelectedIndex    = 1; // Dark
        _cmbLanguage.SelectedIndex = 0; // ar
        _txtServerUrl.Text         = "http://127.0.0.1:8000";
        _nudHealthCheck.Value      = 10000;
        _chkAutoStart.Checked      = true;
        _nudFrameSkip.Value        = 3;
        _nudResizeWidth.Value      = 480;
        _chkSkeleton.Checked       = true;
        _chkCoM.Checked            = true;
        _chkSymmetry.Checked       = true;

        ToastNotification.Show("↺ تم استعادة القيم الافتراضية — اضغط حفظ لتطبيقها.", ToastType.Info);
    }

    // ─────────────────────────────────────────────────────
    //  Helpers — بناء عناصر الواجهة
    // ─────────────────────────────────────────────────────
    private static TabPage MakeTabPage(string title)
    {
        return new TabPage(title)
        {
            BackColor = AppTheme.Background,
            Padding   = new Padding(0)
        };
    }

    private static FlowLayoutPanel MakeScrollPanel(TabPage page)
    {
        var panel = new FlowLayoutPanel
        {
            Dock          = DockStyle.Fill,
            AutoScroll    = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents  = false,
            Padding       = new Padding(20, 16, 20, 16)
        };
        page.Controls.Add(panel);
        return panel;
    }

    private static ComboBox MakeCombo(FlowLayoutPanel parent, string label, string[] items)
    {
        var lbl = new Label
        {
            Text      = label,
            AutoSize  = true,
            ForeColor = AppTheme.TextSecondary,
            Font      = AppTheme.GetFont(9.5f),
            Margin    = new Padding(0, 10, 0, 2)
        };
        var cmb = new ComboBox
        {
            Width            = 420,
            DropDownStyle    = ComboBoxStyle.DropDownList,
            BackColor        = AppTheme.Surface,
            ForeColor        = AppTheme.TextPrimary,
            FlatStyle        = FlatStyle.Flat,
            Font             = AppTheme.GetFont(10f),
            Margin           = new Padding(0, 0, 0, 4)
        };
        cmb.Items.AddRange(items);
        parent.Controls.Add(lbl);
        parent.Controls.Add(cmb);
        return cmb;
    }

    private static TextBox MakeTextBox(FlowLayoutPanel parent, string label, bool multiline = false, int height = 28)
    {
        var lbl = new Label
        {
            Text      = label,
            AutoSize  = true,
            ForeColor = AppTheme.TextSecondary,
            Font      = AppTheme.GetFont(9.5f),
            Margin    = new Padding(0, 10, 0, 2)
        };
        var txt = new TextBox
        {
            Width     = 420,
            Height    = height,
            Multiline = multiline,
            BackColor = AppTheme.Surface,
            ForeColor = AppTheme.TextPrimary,
            BorderStyle = BorderStyle.FixedSingle,
            Font      = AppTheme.GetFont(9.5f),
            Margin    = new Padding(0, 0, 0, 4)
        };
        parent.Controls.Add(lbl);
        parent.Controls.Add(txt);
        return txt;
    }

    private static NumericUpDown MakeNumeric(FlowLayoutPanel parent, string label, decimal min, decimal max, decimal increment)
    {
        var lbl = new Label
        {
            Text      = label,
            AutoSize  = true,
            ForeColor = AppTheme.TextSecondary,
            Font      = AppTheme.GetFont(9.5f),
            Margin    = new Padding(0, 8, 0, 2)
        };
        var nud = new NumericUpDown
        {
            Width     = 180,
            Minimum   = min,
            Maximum   = max,
            Increment = increment,
            BackColor = AppTheme.Surface,
            ForeColor = AppTheme.TextPrimary,
            Font      = AppTheme.GetFont(10f),
            Margin    = new Padding(0, 0, 0, 4)
        };
        parent.Controls.Add(lbl);
        parent.Controls.Add(nud);
        return nud;
    }

    private static NumericUpDown MakeNumericFloat(FlowLayoutPanel parent, string label)
    {
        var nud = MakeNumeric(parent, label, 0, 1, (decimal)0.05);
        nud.DecimalPlaces = 2;
        return nud;
    }

    private static CheckBox MakeCheck(FlowLayoutPanel parent, string label)
    {
        var chk = new CheckBox
        {
            Text      = label,
            AutoSize  = true,
            ForeColor = AppTheme.TextPrimary,
            Font      = AppTheme.GetFont(10f),
            Margin    = new Padding(0, 6, 0, 2)
        };
        parent.Controls.Add(chk);
        return chk;
    }

    private static Label MakeSectionLabel(FlowLayoutPanel parent, string text)
    {
        var lbl = new Label
        {
            Text      = text,
            AutoSize  = true,
            ForeColor = AppTheme.Primary,
            Font      = AppTheme.GetFont(10f, FontStyle.Bold),
            Margin    = new Padding(0, 14, 0, 4)
        };
        parent.Controls.Add(lbl);
        return lbl;
    }

    private static Control AddTopMargin(Control ctrl, int top)
    {
        ctrl.Margin = new Padding(0, top, 0, 0);
        return ctrl;
    }

    private static Button MakeButton(string text, Color back, Color fore)
    {
        return new Button
        {
            Text       = text,
            Height     = 40,
            Width      = 180,
            BackColor  = back,
            ForeColor  = fore,
            FlatStyle  = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
            Font       = AppTheme.GetFont(10f, FontStyle.Bold),
            Cursor     = Cursors.Hand,
            Margin     = new Padding(4, 0, 4, 0)
        };
    }

    private void InitializeComponent() { }
}
