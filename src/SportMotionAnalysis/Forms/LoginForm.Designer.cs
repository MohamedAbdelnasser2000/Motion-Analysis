namespace SportMotionAnalysis.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblTitle = new System.Windows.Forms.Label();
        this.txtUsername = new System.Windows.Forms.TextBox();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.btnLogin = new System.Windows.Forms.Button();
        this.lblError = new System.Windows.Forms.Label();
        this.lblUser = new System.Windows.Forms.Label();
        this.lblPass = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new System.Drawing.Point(90, 30);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(200, 25);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "نظام تحليل الحركة الرياضية";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblUser
        // 
        this.lblUser.AutoSize = true;
        this.lblUser.Location = new System.Drawing.Point(280, 90);
        this.lblUser.Name = "lblUser";
        this.lblUser.Size = new System.Drawing.Size(80, 15);
        this.lblUser.TabIndex = 1;
        this.lblUser.Text = "اسم المستخدم";
        // 
        // txtUsername
        // 
        this.txtUsername.Location = new System.Drawing.Point(50, 90);
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.Size = new System.Drawing.Size(220, 23);
        this.txtUsername.TabIndex = 2;
        // 
        // lblPass
        // 
        this.lblPass.AutoSize = true;
        this.lblPass.Location = new System.Drawing.Point(280, 140);
        this.lblPass.Name = "lblPass";
        this.lblPass.Size = new System.Drawing.Size(60, 15);
        this.lblPass.TabIndex = 3;
        this.lblPass.Text = "كلمة المرور";
        // 
        // txtPassword
        // 
        this.txtPassword.Location = new System.Drawing.Point(50, 140);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PasswordChar = '*';
        this.txtPassword.Size = new System.Drawing.Size(220, 23);
        this.txtPassword.TabIndex = 4;
        // 
        // btnLogin
        // 
        this.btnLogin.Location = new System.Drawing.Point(50, 190);
        this.btnLogin.Name = "btnLogin";
        this.btnLogin.Size = new System.Drawing.Size(220, 40);
        this.btnLogin.TabIndex = 5;
        this.btnLogin.Text = "تسجيل الدخول";
        this.btnLogin.UseVisualStyleBackColor = true;
        this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
        // 
        // lblError
        // 
        this.lblError.AutoSize = true;
        this.lblError.Location = new System.Drawing.Point(50, 240);
        this.lblError.Name = "lblError";
        this.lblError.Size = new System.Drawing.Size(0, 15);
        this.lblError.TabIndex = 6;
        this.lblError.Visible = false;
        // 
        // LoginForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(400, 300);
        this.Controls.Add(this.lblError);
        this.Controls.Add(this.btnLogin);
        this.Controls.Add(this.txtPassword);
        this.Controls.Add(this.lblPass);
        this.Controls.Add(this.txtUsername);
        this.Controls.Add(this.lblUser);
        this.Controls.Add(this.lblTitle);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "LoginForm";
        this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "تسجيل الدخول";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Button btnLogin;
    private System.Windows.Forms.Label lblError;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.Label lblPass;
}
