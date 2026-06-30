using System.ComponentModel;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.Data.Repositories;
using SportMotionAnalysis.UI.Themes;
using Serilog;

namespace SportMotionAnalysis.Forms;

[DesignerCategory("Code")]
public partial class CalibrationForm : Form
{
    private readonly ICalibrationService _calibrationService;
    private readonly SessionRepository _sessionRepo;
    private ComboBox _cmbSessions = null!;
    private TextBox _txtMovement = null!;
    private Button _btnCalibrate = null!;
    private Label _lblStatus = null!;

    public CalibrationForm()
    {
        InitializeComponent();
    }

    public CalibrationForm(ICalibrationService calibrationService, SessionRepository sessionRepo)
    {
        _calibrationService = calibrationService;
        _sessionRepo = sessionRepo;
        
        InitializeComponent();
        SetupUI();
        _ = LoadSessionsAsync();
    }

    private void SetupUI()
    {
        this.Text = "معايرة الحركة المثالية";
        this.Size = new System.Drawing.Size(600, 400);
        this.BackColor = AppTheme.Background;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.StartPosition = FormStartPosition.CenterParent;

        var lblTitle = new Label 
        { 
            Text = "استخراج الزوايا المرجعية من جلسة مسجلة", 
            Dock = DockStyle.Top, 
            Height = 50, 
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter, 
            Font = AppTheme.FontBold(14), 
            ForeColor = AppTheme.Primary 
        };
        
        var pnlBody = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

        var lblSession = new Label { Text = "رقم الجلسة المسجلة:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
        _cmbSessions = new ComboBox 
        { 
            Location = new System.Drawing.Point(180, 20), 
            Width = 350, 
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = "DisplayInfo",
            ValueMember = "Id"
        };

        var lblMovement = new Label { Text = "اسم الحركة (النموذج):", Location = new System.Drawing.Point(20, 70), AutoSize = true };
        _txtMovement = new TextBox { Location = new System.Drawing.Point(180, 70), Width = 350 };

        _btnCalibrate = new Button { Text = "بدء استخراج المرجع", Location = new System.Drawing.Point(180, 120), Width = 200, Height = 40 };
        AppTheme.ApplySuccessButton(_btnCalibrate);
        
        _btnCalibrate.Click += async (s, e) => await CalibrateAsync();

        _lblStatus = new Label 
        { 
            Location = new System.Drawing.Point(20, 180), 
            Width = 500, 
            Height = 100, 
            ForeColor = AppTheme.StatusGreen, 
            Font = AppTheme.FontBold(12) 
        };

        pnlBody.Controls.Add(lblSession);
        pnlBody.Controls.Add(_cmbSessions);
        pnlBody.Controls.Add(lblMovement);
        pnlBody.Controls.Add(_txtMovement);
        pnlBody.Controls.Add(_btnCalibrate);
        pnlBody.Controls.Add(_lblStatus);

        this.Controls.Add(pnlBody);
        this.Controls.Add(lblTitle);
    }

    private async Task LoadSessionsAsync()
    {
        try
        {
            var sessions = await _sessionRepo.GetAllAsync();
            // تصفية الجلسات التي لها درجات أو بيانات فقط (أو جلب الكل)
            var sessionList = sessions.OrderByDescending(s => s.RecordedAt).Select(s => new
            {
                s.Id,
                DisplayInfo = $"جلسة #{s.Id} - {s.Athlete?.Name ?? "غير محدد"} - {s.MovementType} ({s.RecordedAt:yyyy/MM/dd})"
            }).ToList();

            if (sessionList.Any())
            {
                _cmbSessions.DataSource = sessionList;
            }
            else
            {
                _lblStatus.Text = "لا توجد جلسات مسجلة لاستخراج مرجع منها.";
                _lblStatus.ForeColor = AppTheme.StatusRed;
                _btnCalibrate.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to load sessions in CalibrationForm");
            _lblStatus.Text = "فشل تحميل الجلسات من قاعدة البيانات.";
            _lblStatus.ForeColor = AppTheme.StatusRed;
        }
    }

    private async Task CalibrateAsync()
    {
        if (_cmbSessions.SelectedValue == null || !int.TryParse(_cmbSessions.SelectedValue.ToString(), out int sessionId))
        {
            MessageBox.Show("الرجاء اختيار جلسة مسجلة صحيحة.");
            return;
        }

        string movement = _txtMovement.Text.Trim();
        if (string.IsNullOrEmpty(movement))
        {
            MessageBox.Show("الرجاء إدخال اسم النموذج/الحركة.");
            return;
        }

        _btnCalibrate.Enabled = false;
        _lblStatus.ForeColor = AppTheme.TextPrimary;
        _lblStatus.Text = "جاري قراءة زوايا الجلسة وحساب النطاقات المرجعية...";

        try
        {
            var referenceData = await _calibrationService.CalibrateFromSessionAsync(sessionId, movement, "تمت المعايرة من النظام");
            _lblStatus.ForeColor = AppTheme.StatusGreen;
            _lblStatus.Text = $"تمت المعايرة بنجاح.\nتم حفظ البيانات للحركة: {referenceData.MovementName}\nراجع قاعدة البيانات للزوايا المحسوبة.";
            _txtMovement.Clear();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Calibration extraction failed");
            _lblStatus.Text = $"حدث خطأ: {ex.Message}";
            _lblStatus.ForeColor = AppTheme.StatusRed;
        }
        finally
        {
            _btnCalibrate.Enabled = true;
        }
    }

    private void InitializeComponent() {}
}
