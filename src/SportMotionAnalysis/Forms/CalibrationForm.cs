using System.ComponentModel;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.Forms;

[DesignerCategory("Code")]
public partial class CalibrationForm : Form
{
    private readonly ICalibrationService _calibrationService;
    private ComboBox _cmbSessions;
    private TextBox _txtMovement;
    private Button _btnCalibrate;
    private Label _lblStatus;

    public CalibrationForm()
    {
        InitializeComponent();
    }

    public CalibrationForm(ICalibrationService calibrationService)
    {
        _calibrationService = calibrationService;
        SetupUI();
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

        var lblSession = new Label { Text = "رقم الجلسة (ID):", Location = new System.Drawing.Point(20, 20), AutoSize = true };
        _cmbSessions = new ComboBox { Location = new System.Drawing.Point(180, 20), Width = 200, DropDownStyle = ComboBoxStyle.DropDown };
        _cmbSessions.Items.AddRange(new object[] { "1", "2", "3" }); // أمثلة تجريبية

        var lblMovement = new Label { Text = "نوع الحركة (مثال: Squat):", Location = new System.Drawing.Point(20, 70), AutoSize = true };
        _txtMovement = new TextBox { Location = new System.Drawing.Point(180, 70), Width = 200 };

        _btnCalibrate = new Button { Text = "بدء المعايرة", Location = new System.Drawing.Point(180, 120), Width = 200, Height = 40 };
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

    private async Task CalibrateAsync()
    {
        if (!int.TryParse(_cmbSessions.Text, out int sessionId))
        {
            MessageBox.Show("الرجاء إدخال رقم جلسة صحيح.");
            return;
        }

        string movement = _txtMovement.Text.Trim();
        if (string.IsNullOrEmpty(movement))
        {
            MessageBox.Show("الرجاء إدخال نوع الحركة.");
            return;
        }

        _btnCalibrate.Enabled = false;
        _lblStatus.ForeColor = AppTheme.TextPrimary;
        _lblStatus.Text = "جاري المعايرة وحساب الزوايا المرجعية...";

        try
        {
            var referenceData = await _calibrationService.CalibrateFromSessionAsync(sessionId, movement, "تمت المعايرة من النظام");
            _lblStatus.ForeColor = AppTheme.StatusGreen;
            _lblStatus.Text = $"تمت المعايرة بنجاح.\nتم حفظ البيانات للحركة: {referenceData.MovementName}";
        }
        catch (Exception ex)
        {
            _lblStatus.Text = $"خطأ: {ex.Message}";
            _lblStatus.ForeColor = AppTheme.StatusRed;
        }
        finally
        {
            _btnCalibrate.Enabled = true;
        }
    }

    private void InitializeComponent() {}
}
