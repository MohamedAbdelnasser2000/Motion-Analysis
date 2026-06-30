using System.ComponentModel;
using System.Diagnostics;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Core.Services;
using SportMotionAnalysis.Data.Repositories;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.Forms;

/// <summary>
/// نافذة إنشاء وإدارة التقارير (PDF + Excel)
/// </summary>
[DesignerCategory("Code")]
public partial class ReportsForm : Form
{
    private readonly ReportBuilderService _builder;
    private readonly PdfReportService     _pdfService;
    private readonly ExcelExportService   _excelService;
    private readonly SessionRepository    _sessionRepo;
    private readonly AthleteRepository    _athleteRepo;

    // ── عناصر الواجهة ──────────────────────────────
    private ComboBox    _cmbReportType   = null!;
    private ComboBox    _cmbAthlete      = null!;
    private ComboBox    _cmbSession      = null!;
    private NumericUpDown _nudSessionCount = null!;
    private Label       _lblSessionCount = null!;
    private Label       _lblSession      = null!;
    private Button      _btnGenerate     = null!;
    private Button      _btnOpenFolder   = null!;
    private ProgressBar _progressBar     = null!;
    private Label       _lblStatus       = null!;
    private Panel       _panelPreview    = null!;
    private PictureBox  _picPreview      = null!;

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
        Text            = "إنشاء التقارير";
        Size            = new Size(900, 620);
        MinimumSize     = new Size(800, 560);
        BackColor       = AppTheme.Background;
        RightToLeft     = RightToLeft.Yes;
        StartPosition   = FormStartPosition.CenterParent;

        // ── الشريط العلوي ──────────────────────────
        var header = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 60,
            BackColor = AppTheme.Primary
        };
        var lblTitle = new Label
        {
            Text      = "📊  نظام التقارير",
            ForeColor = Color.White,
            Font      = new Font("Arial", 16, FontStyle.Bold),
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };
        header.Controls.Add(lblTitle);

        // ── اللوحة اليسرى (الإعدادات) ─────────────
        var panelSettings = new Panel
        {
            Dock      = DockStyle.Right,
            Width     = 300,
            BackColor = Color.FromArgb(25, 25, 45),
            Padding   = new Padding(14)
        };

        int y = 14;

        // نوع التقرير
        AddLabel(panelSettings, "نوع التقرير:", ref y);
        _cmbReportType = AddCombo(panelSettings, ref y, new[]
        {
            "تقرير جلسة واحدة (PDF)",
            "تقرير مقارنة الأداء (PDF)",
            "تقرير التقدم (PDF)",
            "تصدير Excel للجلسة"
        });
        _cmbReportType.SelectedIndex = 0;
        _cmbReportType.SelectedIndexChanged += OnReportTypeChanged;

        // الرياضي
        AddLabel(panelSettings, "الرياضي:", ref y);
        _cmbAthlete = AddCombo(panelSettings, ref y, Array.Empty<string>());
        _cmbAthlete.SelectedIndexChanged += async (s, e) => await LoadSessionsAsync();

        // الجلسة
        _lblSession = AddLabel(panelSettings, "الجلسة:", ref y);
        _cmbSession = AddCombo(panelSettings, ref y, Array.Empty<string>());

        // عدد الجلسات (للتقرير التقدمي)
        _lblSessionCount = AddLabel(panelSettings, "عدد الجلسات:", ref y);
        _nudSessionCount = new NumericUpDown
        {
            Location  = new Point(14, y),
            Width     = 272,
            Minimum   = 2,
            Maximum   = 50,
            Value     = 10,
            BackColor = Color.FromArgb(35, 35, 60),
            ForeColor = AppTheme.TextPrimary,
            Font      = new Font("Arial", 11),
            Visible   = false
        };
        panelSettings.Controls.Add(_nudSessionCount);
        y += 40;

        y += 10;
        // زر إنشاء
        _btnGenerate = new Button
        {
            Location  = new Point(14, y),
            Width     = 272,
            Height    = 44,
            Text      = "⚡  إنشاء التقرير",
            BackColor = AppTheme.Primary,
            ForeColor = Color.White,
            Font      = new Font("Arial", 12, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand
        };
        _btnGenerate.FlatAppearance.BorderSize = 0;
        _btnGenerate.Click += OnGenerateClick;
        panelSettings.Controls.Add(_btnGenerate);
        y += 54;

        // زر فتح المجلد
        _btnOpenFolder = new Button
        {
            Location  = new Point(14, y),
            Width     = 272,
            Height    = 36,
            Text      = "📁  فتح مجلد التقارير",
            BackColor = Color.FromArgb(40, 40, 65),
            ForeColor = AppTheme.TextSecondary,
            Font      = new Font("Arial", 10),
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand
        };
        _btnOpenFolder.FlatAppearance.BorderColor = AppTheme.Border;
        _btnOpenFolder.Click += (s, e) => OpenReportsFolder();
        panelSettings.Controls.Add(_btnOpenFolder);
        y += 46;

        // شريط التقدم
        _progressBar = new ProgressBar
        {
            Location = new Point(14, y),
            Width    = 272,
            Height   = 8,
            Style    = ProgressBarStyle.Marquee,
            Visible  = false
        };
        panelSettings.Controls.Add(_progressBar);

        // حالة
        _lblStatus = new Label
        {
            Location  = new Point(14, y + 14),
            Width     = 272,
            Height    = 50,
            Text      = "اختر نوع التقرير وابدأ",
            ForeColor = AppTheme.TextSecondary,
            Font      = new Font("Arial", 9),
            TextAlign = ContentAlignment.TopRight
        };
        panelSettings.Controls.Add(_lblStatus);

        // ── منطقة المعاينة (اليمين) ────────────────
        _panelPreview = new Panel
        {
            Dock      = DockStyle.Fill,
            BackColor = Color.FromArgb(15, 15, 30),
            Padding   = new Padding(20)
        };

        var lblPreviewHint = new Label
        {
            Text      = "سيظهر هنا ملخص التقرير بعد الإنشاء",
            ForeColor = Color.FromArgb(80, 80, 120),
            Font      = new Font("Arial", 13),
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

        Controls.Add(header);
        Controls.Add(panelSettings);
        Controls.Add(_panelPreview);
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
