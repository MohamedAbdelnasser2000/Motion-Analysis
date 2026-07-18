using System.ComponentModel;
using System.Diagnostics;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Core.Services;
using SportMotionAnalysis.Data.Repositories;
using SportMotionAnalysis.UI.Themes;
using SportMotionAnalysis.UI.Controls;

namespace SportMotionAnalysis.Forms;

/// <summary>
/// نافذة إنشاء وإدارة التقارير (PDF + Excel)
/// </summary>

public partial class ReportsForm : Form
{
    private readonly ReportBuilderService? _builder;
    private readonly PdfReportService?    _pdfService;
    private readonly ExcelExportService?  _excelService;
    private readonly SessionRepository?   _sessionRepo;
    private readonly AthleteRepository?   _athleteRepo;

    // ── عناصر الواجهة ──────────────────────────────
    private ComboBox?   _cmbReportType;
    private ComboBox?   _cmbAthlete;
    private ComboBox?   _cmbSession;
    private NumericUpDown? _nudSessionCount;
    private Label?      _lblSessionCount;
    private Label?      _lblSession;
    private Button?     _btnGenerate;
    private Button?     _btnOpenFolder;
    private ProgressBar? _progressBar;
    private Label?      _lblStatus;
    private Panel?      _panelPreview;
    private PictureBox? _picPreview;

    private List<Session> _sessions = new();
    private List<object>  _athletes = new();

    // ── للعرض المؤقت ──────────────────────────────
    private string? _lastOutputPath;

    public ReportsForm(
        ReportBuilderService builder,
        PdfReportService     pdfService,
        ExcelExportService   excelService,
        SessionRepository    sessionRepo,
        AthleteRepository    athleteRepo)
    {
        _builder      = builder;
        _pdfService   = pdfService;
        _excelService = excelService;
        _sessionRepo  = sessionRepo;
        _athleteRepo  = athleteRepo;

        InitializeComponent();
        SetupUI();
        _ = LoadDataAsync();
    }

    public ReportsForm() { InitializeComponent(); }

    // ════════════════════════════════════════════════════════
    // بناء الواجهة
    // ════════════════════════════════════════════════════════
    private void SetupUI()
    {
        Text            = "Reports — KINEMATIX PRO";
        Size            = new Size(1100, 700);
        MinimumSize     = new Size(800, 560);
        BackColor       = AppTheme.Background;
        RightToLeft     = RightToLeft.No; // Enforce LTR
        StartPosition   = FormStartPosition.CenterParent;

        // ── Header ──────────────────────────
        var header = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 70,
            BackColor = AppTheme.Background,
            Padding   = new Padding(20)
        };
        var lblTitle = new Label
        {
            Text      = "REPORT GENERATION",
            ForeColor = AppTheme.OnSurface,
            Font      = AppTheme.FontHeadline(),
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        header.Controls.Add(lblTitle);

        // ── Settings (Left Panel) ─────────────
        var panelSettings = new GlassCardPanel
        {
            Dock      = DockStyle.Left,
            Width     = 360,
            Margin    = new Padding(16),
            Padding   = new Padding(20)
        };

        int y = 20;
        int elementWidth = 320;

        // Report Type
        AddLabel(panelSettings, "Report Type:", ref y);
        _cmbReportType = AddCombo(panelSettings, ref y, new[]
        {
            "Single Session Report (PDF)",
            "Performance Comparison (PDF)",
            "Progress Report (PDF)",
            "Session Export (Excel)"
        }, elementWidth);
        _cmbReportType.SelectedIndex = 0;
        _cmbReportType.SelectedIndexChanged += OnReportTypeChanged;

        y += 10;
        // Athlete
        AddLabel(panelSettings, "Athlete:", ref y);
        _cmbAthlete = AddCombo(panelSettings, ref y, Array.Empty<string>(), elementWidth);
        _cmbAthlete.SelectedIndexChanged += async (s, e) => await LoadSessionsAsync();

        y += 10;
        // Session
        _lblSession = AddLabel(panelSettings, "Session:", ref y);
        _cmbSession = AddCombo(panelSettings, ref y, Array.Empty<string>(), elementWidth);

        y += 10;
        // Session Count (for Progress Report)
        _lblSessionCount = AddLabel(panelSettings, "Number of Sessions:", ref y);
        _nudSessionCount = new NumericUpDown
        {
            Location  = new Point(20, y),
            Width     = elementWidth,
            Minimum   = 2,
            Maximum   = 50,
            Value     = 10,
            BackColor = AppTheme.SurfaceContainerHighest,
            ForeColor = AppTheme.OnSurface,
            Font      = AppTheme.GetFont(10f),
            Visible   = false,
            BorderStyle = BorderStyle.FixedSingle
        };
        panelSettings.Controls.Add(_nudSessionCount);
        y += 40;

        y += 20;
        // Generate Button
        _btnGenerate = new Button
        {
            Location  = new Point(20, y),
            Width     = elementWidth,
            Height    = 48,
            Text      = "Generate Report",
            BackColor = AppTheme.PrimaryContainer,
            ForeColor = AppTheme.OnPrimary,
            Font      = AppTheme.FontBold(),
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand
        };
        _btnGenerate.FlatAppearance.BorderSize = 0;
        _btnGenerate.Click += OnGenerateClick;
        panelSettings.Controls.Add(_btnGenerate);
        y += 60;

        // Open Folder Button
        _btnOpenFolder = new Button
        {
            Location  = new Point(20, y),
            Width     = elementWidth,
            Height    = 40,
            Text      = "Open Reports Folder",
            BackColor = AppTheme.SurfaceContainerHighest,
            ForeColor = AppTheme.OnSurface,
            Font      = AppTheme.GetFont(10f),
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand
        };
        _btnOpenFolder.FlatAppearance.BorderSize = 0;
        _btnOpenFolder.Click += (s, e) => OpenReportsFolder();
        panelSettings.Controls.Add(_btnOpenFolder);
        y += 60;

        // Progress Bar
        _progressBar = new ProgressBar
        {
            Location = new Point(20, y),
            Width    = elementWidth,
            Height   = 8,
            Style    = ProgressBarStyle.Marquee,
            Visible  = false
        };
        panelSettings.Controls.Add(_progressBar);

        // Status Label
        _lblStatus = new Label
        {
            Location  = new Point(20, y + 16),
            Width     = elementWidth,
            Height    = 50,
            Text      = "Select report type and begin",
            ForeColor = AppTheme.OnSurfaceVariant,
            Font      = AppTheme.FontSmall(),
            TextAlign = ContentAlignment.TopLeft
        };
        panelSettings.Controls.Add(_lblStatus);

        // ── Preview Area (Right Panel/Fill) ────────────────
        _panelPreview = new GlassCardPanel
        {
            Dock      = DockStyle.Fill,
            Padding   = new Padding(20),
            Margin    = new Padding(16)
        };

        var lblPreviewHint = new Label
        {
            Text      = "Preview will appear here after generation",
            ForeColor = AppTheme.OnSurfaceVariant,
            Font      = AppTheme.FontHeadline(),
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };

        _picPreview = new PictureBox
        {
            Dock      = DockStyle.Fill,
            SizeMode  = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent,
            Visible   = false
        };

        _panelPreview.Controls.Add(_picPreview);
        _panelPreview.Controls.Add(lblPreviewHint);

        var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
        pnlMain.Controls.Add(_panelPreview);
        pnlMain.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 16 }); // Spacer
        pnlMain.Controls.Add(panelSettings);

        Controls.Add(pnlMain);
        Controls.Add(header);
    }

    private Label AddLabel(Control parent, string text, ref int y)
    {
        var lbl = new Label
        {
            Text = text,
            Location = new Point(20, y),
            AutoSize = true,
            ForeColor = AppTheme.OnSurfaceVariant,
            Font = AppTheme.FontSmall()
        };
        parent.Controls.Add(lbl);
        y += 24;
        return lbl;
    }

    private ComboBox AddCombo(Control parent, ref int y, object[] items, int width = 272)
    {
        var cmb = new ComboBox
        {
            Location = new Point(20, y),
            Width = width,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = AppTheme.SurfaceContainerHighest,
            ForeColor = AppTheme.OnSurface,
            Font = AppTheme.GetFont(10f)
        };
        if (items != null)
        {
            cmb.Items.AddRange(items);
        }
        parent.Controls.Add(cmb);
        y += 40;
        return cmb;
    }

    // ════════════════════════════════════════════════════════
    // تحميل البيانات
    // ════════════════════════════════════════════════════════
    private async Task LoadDataAsync()
    {
        try
        {
            var athletes = await _athleteRepo.GetAllAsync();
            _cmbAthlete.BeginInvoke(() =>
            {
                _cmbAthlete.Items.Clear();
                foreach (var a in athletes)
                    _cmbAthlete.Items.Add(new AthleteItem(a));
                if (_cmbAthlete.Items.Count > 0)
                    _cmbAthlete.SelectedIndex = 0;
            });
        }
        catch (Exception ex)
        {
            SetStatus($"خطأ في تحميل البيانات: {ex.Message}", isError: true);
        }
    }

    private async Task LoadSessionsAsync()
    {
        if (_cmbAthlete.SelectedItem is not AthleteItem item) return;
        try
        {
            var sessions = await _sessionRepo.GetByAthleteAsync(item.Athlete.Id);
            _cmbSession.BeginInvoke(() =>
            {
                _cmbSession.Items.Clear();
                foreach (var s in sessions)
                    _cmbSession.Items.Add(new SessionItem(s));
                if (_cmbSession.Items.Count > 0)
                    _cmbSession.SelectedIndex = 0;
            });
        }
        catch { }
    }

    // ════════════════════════════════════════════════════════
    // إنشاء التقرير
    // ════════════════════════════════════════════════════════
    private async void OnGenerateClick(object? sender, EventArgs e)
    {
        _btnGenerate.Enabled = false;
        _progressBar.Visible = true;
        SetStatus("جارٍ إنشاء التقرير...");

        try
        {
            var reportsDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "SportMotionReports");
            Directory.CreateDirectory(reportsDir);

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            switch (_cmbReportType.SelectedIndex)
            {
                case 0: // جلسة واحدة PDF
                    await GenerateSessionPdfAsync(reportsDir, timestamp);
                    break;
                case 1: // مقارنة PDF
                    await GenerateSessionPdfAsync(reportsDir, timestamp); // يستخدم نفس البيانات
                    break;
                case 2: // تقدم PDF
                    await GenerateProgressPdfAsync(reportsDir, timestamp);
                    break;
                case 3: // Excel
                    await GenerateExcelAsync(reportsDir, timestamp);
                    break;
            }
        }
        catch (Exception ex)
        {
            SetStatus($"❌ خطأ: {ex.Message}", isError: true);
        }
        finally
        {
            _btnGenerate.Enabled = true;
            _progressBar.Visible = false;
        }
    }

    private async Task GenerateSessionPdfAsync(string dir, string ts)
    {
        if (_cmbSession.SelectedItem is not SessionItem item)
        { SetStatus("اختر جلسة أولاً", isError: true); return; }

        var data    = await _builder.BuildSessionReportDataAsync(item.Session.Id);
        var path    = Path.Combine(dir, $"session_{item.Session.Id}_{ts}.pdf");
        await _pdfService.GenerateSessionReportAsync(data, path);
        _lastOutputPath = path;
        SetStatus($"✅ تم إنشاء التقرير:\n{Path.GetFileName(path)}");
        OfferOpenFile(path);
    }

    private async Task GenerateProgressPdfAsync(string dir, string ts)
    {
        if (_cmbAthlete.SelectedItem is not AthleteItem item)
        { SetStatus("اختر رياضياً أولاً", isError: true); return; }

        var data = await _builder.BuildProgressDataAsync(item.Athlete.Id, (int)_nudSessionCount.Value);
        var path = Path.Combine(dir, $"progress_{item.Athlete.Id}_{ts}.pdf");
        await _pdfService.GenerateProgressReportAsync(data, path);
        _lastOutputPath = path;
        SetStatus($"✅ تم إنشاء تقرير التقدم:\n{Path.GetFileName(path)}");
        OfferOpenFile(path);
    }

    private async Task GenerateExcelAsync(string dir, string ts)
    {
        if (_cmbSession.SelectedItem is not SessionItem item)
        { SetStatus("اختر جلسة أولاً", isError: true); return; }

        var path = Path.Combine(dir, $"angles_{item.Session.Id}_{ts}.xlsx");
        await _excelService.ExportSessionAnglesAsync(item.Session.Id, path);
        _lastOutputPath = path;
        SetStatus($"✅ تم التصدير:\n{Path.GetFileName(path)}");
        OfferOpenFile(path);
    }

    // ════════════════════════════════════════════════════════
    // مساعدات الواجهة
    // ════════════════════════════════════════════════════════
    private void OnReportTypeChanged(object? sender, EventArgs e)
    {
        bool isProgress = _cmbReportType.SelectedIndex == 2;
        _lblSessionCount.Visible = isProgress;
        _nudSessionCount.Visible = isProgress;
        _lblSession.Visible      = !isProgress;
        _cmbSession.Visible      = !isProgress;
    }

    private void OfferOpenFile(string path)
    {
        var res = MessageBox.Show(
            $"تم إنشاء الملف بنجاح!\n\nهل تريد فتحه الآن؟",
            "تم",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information);
        if (res == DialogResult.Yes)
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }

    private void OpenReportsFolder()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "SportMotionReports");
        Directory.CreateDirectory(dir);
        Process.Start(new ProcessStartInfo(dir) { UseShellExecute = true });
    }

    private void SetStatus(string msg, bool isError = false)
    {
        if (_lblStatus.IsDisposed) return;
        _lblStatus.BeginInvoke(() =>
        {
            _lblStatus.Text      = msg;
            _lblStatus.ForeColor = isError ? AppTheme.StatusRed : AppTheme.StatusGreen;
        });
    }

    // ── helpers لبناء الـ UI ─────────────────────────────────
    private Label AddLabel(Panel parent, string text, ref int y)
    {
        var lbl = new Label
        {
            Text      = text,
            Location  = new Point(14, y),
            Width     = 272,
            Height    = 22,
            ForeColor = AppTheme.TextSecondary,
            Font      = new Font("Arial", 9)
        };
        parent.Controls.Add(lbl);
        y += 22;
        return lbl;
    }

    private ComboBox AddCombo(Panel parent, ref int y, string[] items)
    {
        var cmb = new ComboBox
        {
            Location      = new Point(14, y),
            Width         = 272,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor     = Color.FromArgb(35, 35, 60),
            ForeColor     = AppTheme.TextPrimary,
            Font          = new Font("Arial", 10),
            FlatStyle     = FlatStyle.Flat
        };
        cmb.Items.AddRange(items);
        parent.Controls.Add(cmb);
        y += 38;
        return cmb;
    }

    // ── wrapper classes ──────────────────────────────────────
    private record AthleteItem(Athlete Athlete)
    {
        public override string ToString() => Athlete.Name;
    }

    private record SessionItem(Session Session)
    {
        public override string ToString()
            => $"[{Session.Id}] {Session.RecordedAt:yyyy/MM/dd} - {Session.MovementType}";
    }
}
