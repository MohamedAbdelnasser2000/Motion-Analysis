using System.ComponentModel;
using SportMotionAnalysis.UI.Themes;
using SportMotionAnalysis.UI.Localization;
using SportMotionAnalysis.UI.Controls.Notifications;

namespace SportMotionAnalysis.Forms;

[DesignerCategory("Code")]
public partial class SettingsForm : Form
{
    private ComboBox _cmbTheme = null!;
    private ComboBox _cmbLanguage = null!;
    private TextBox _txtPythonUrl = null!;
    private Button _btnSave = null!;

    public SettingsForm()
    {
        InitializeComponent();
        SetupUI();
        LoadCurrentSettings();
    }

    private void SetupUI()
    {
        this.Text = "إعدادات النظام";
        this.Size = new System.Drawing.Size(500, 400);
        this.BackColor = AppTheme.Background;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

        int startY = 20;
        int spacing = 60;

        // Theme
        var lblTheme = new Label { Text = "المظهر (Theme):", Location = new System.Drawing.Point(20, startY), AutoSize = true, ForeColor = AppTheme.TextPrimary };
        _cmbTheme = new ComboBox { Location = new System.Drawing.Point(180, startY), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbTheme.Items.AddRange(new object[] { "فاتح (Light)", "داكن (Dark)" });
        
        // Language
        var lblLanguage = new Label { Text = "اللغة:", Location = new System.Drawing.Point(20, startY + spacing), AutoSize = true, ForeColor = AppTheme.TextPrimary };
        _cmbLanguage = new ComboBox { Location = new System.Drawing.Point(180, startY + spacing), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbLanguage.Items.AddRange(new object[] { "العربية", "English" });

        // Python URL
        var lblPython = new Label { Text = "رابط خادم الذكاء الاصطناعي:", Location = new System.Drawing.Point(20, startY + spacing * 2), AutoSize = true, ForeColor = AppTheme.TextPrimary };
        _txtPythonUrl = new TextBox { Location = new System.Drawing.Point(180, startY + spacing * 2), Width = 250 };



        // Save Button
        _btnSave = new Button { Text = "حفظ الإعدادات", Location = new System.Drawing.Point(180, startY + spacing * 3), Width = 150, Height = 40 };
        AppTheme.ApplyPrimaryButton(_btnSave);
        _btnSave.Click += BtnSave_Click;

        pnlMain.Controls.AddRange(new Control[] {
            lblTheme, _cmbTheme,
            lblLanguage, _cmbLanguage,
            lblPython, _txtPythonUrl,
            _btnSave
        });

        this.Controls.Add(pnlMain);
    }

    private void LoadCurrentSettings()
    {
        // محاكاة تحميل الإعدادات من ملف أو Registry (مؤقتاً للواجهة)
        _cmbTheme.SelectedIndex = 1; // افتراضي: داكن
        _cmbLanguage.SelectedIndex = 0; // افتراضي: العربية
        _txtPythonUrl.Text = "http://127.0.0.1:8000";
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        // Apply Theme
        bool isDark = _cmbTheme.SelectedIndex == 1;
        AppTheme.SetDarkMode(isDark);

        // Apply Language
        string lang = _cmbLanguage.SelectedIndex == 0 ? "AR" : "EN";
        LocalizationManager.SetLanguage(lang);

        // Notify User using Custom Toast instead of MessageBox
        ToastNotification.Show(LocalizationManager.GetString("Success") + ": تم حفظ الإعدادات", ToastType.Success);
        
        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void InitializeComponent() {}
}
