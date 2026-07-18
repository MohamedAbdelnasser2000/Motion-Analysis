using System.ComponentModel;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.Forms;


public partial class LoginForm : Form
{
    private readonly IAuthService? _authService;

    public LoginForm()
    {
        InitializeComponent();
    }

    public LoginForm(IAuthService authService)
    {
        InitializeComponent();
        _authService = authService;
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        this.BackColor = AppTheme.Background;
        lblTitle.ForeColor = AppTheme.Primary;
        lblError.ForeColor = AppTheme.StatusRed;
        
        btnLogin.BackColor = AppTheme.Primary;
        btnLogin.ForeColor = AppTheme.TextLight;
        
        txtUsername.Font = AppTheme.GetFont(12);
        txtPassword.Font = AppTheme.GetFont(12);
        lblTitle.Font = AppTheme.GetFont(16, FontStyle.Bold);
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        if (_authService is null)
        {
            ShowError("تعذر تهيئة خدمة تسجيل الدخول.");
            return;
        }

        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowError("الرجاء إدخال اسم المستخدم وكلمة المرور.");
            return;
        }

        btnLogin.Enabled = false;
        btnLogin.Text = "جاري الدخول...";
        lblError.Visible = false;

        var result = await _authService.LoginAsync(username, password);

        if (result.Success)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        else
        {
            ShowError(result.ErrorMessage ?? "فشل تسجيل الدخول");
            btnLogin.Enabled = true;
            btnLogin.Text = "تسجيل الدخول";
        }
    }

    private void ShowError(string message)
    {
        lblError.Text = message;
        lblError.Visible = true;
    }
}
