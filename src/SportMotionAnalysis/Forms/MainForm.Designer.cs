namespace SportMotionAnalysis.Forms;

partial class MainForm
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
        pnlHeader = new Panel();
        pnlUser = new Panel();
        lblUser = new Label();
        lblUserAvatar = new Label();
        lblAppName = new Label();
        pnlSidebar = new Panel();
        btnSettings = new Button();
        btnReports = new Button();
        btnCalibration = new Button();
        btnVideoAnalysis = new Button();
        btnAnalysis = new Button();
        btnDashboard = new Button();
        lblSidebarTitle = new Label();
        btnLogout = new Button();
        pnlStatus = new Panel();
        lblStatusLang = new Label();
        lblStatusNetwork = new Label();
        lblStatusServer = new Label();
        lblStatusCamera = new Label();
        lblStatusMemory = new Label();
        lblStatusFPS = new Label();
        pnlContent = new Panel();
        pnlHeader.SuspendLayout();
        pnlUser.SuspendLayout();
        pnlSidebar.SuspendLayout();
        pnlStatus.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.Controls.Add(pnlUser);
        pnlHeader.Controls.Add(lblAppName);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1280, 64);
        pnlHeader.TabIndex = 0;
        // 
        // pnlUser
        // 
        pnlUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlUser.Controls.Add(lblUser);
        pnlUser.Controls.Add(lblUserAvatar);
        pnlUser.Location = new Point(1050, 12);
        pnlUser.Name = "pnlUser";
        pnlUser.Size = new Size(200, 40);
        pnlUser.TabIndex = 1;
        // 
        // lblUser
        // 
        lblUser.Dock = DockStyle.Fill;
        lblUser.Location = new Point(40, 0);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(160, 40);
        lblUser.TabIndex = 1;
        lblUser.Text = "John Doe (Admin)\nActive";
        lblUser.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblUserAvatar
        // 
        lblUserAvatar.Dock = DockStyle.Left;
        lblUserAvatar.Location = new Point(0, 0);
        lblUserAvatar.Name = "lblUserAvatar";
        lblUserAvatar.Size = new Size(40, 40);
        lblUserAvatar.TabIndex = 0;
        lblUserAvatar.Text = "JD";
        lblUserAvatar.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblAppName
        // 
        lblAppName.AutoSize = true;
        lblAppName.Location = new Point(24, 20);
        lblAppName.Name = "lblAppName";
        lblAppName.Size = new Size(93, 15);
        lblAppName.TabIndex = 0;
        lblAppName.Text = "KINEMATIX PRO";
        // 
        // pnlSidebar
        // 
        pnlSidebar.Controls.Add(btnSettings);
        pnlSidebar.Controls.Add(btnReports);
        pnlSidebar.Controls.Add(btnCalibration);
        pnlSidebar.Controls.Add(btnVideoAnalysis);
        pnlSidebar.Controls.Add(btnAnalysis);
        pnlSidebar.Controls.Add(btnDashboard);
        pnlSidebar.Controls.Add(lblSidebarTitle);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Location = new Point(0, 64);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(240, 663);
        pnlSidebar.TabIndex = 1;
        // 
        // btnSettings
        // 
        btnSettings.Location = new Point(12, 320);
        btnSettings.Name = "btnSettings";
        btnSettings.Size = new Size(216, 48);
        btnSettings.TabIndex = 7;
        btnSettings.Text = "Settings";
        btnSettings.UseVisualStyleBackColor = true;
        btnSettings.Click += btnNav_Click;
        // 
        // btnReports
        // 
        btnReports.Location = new Point(12, 272);
        btnReports.Name = "btnReports";
        btnReports.Size = new Size(216, 48);
        btnReports.TabIndex = 6;
        btnReports.Text = "Reports";
        btnReports.UseVisualStyleBackColor = true;
        btnReports.Click += btnNav_Click;
        // 
        // btnCalibration
        // 
        btnCalibration.Location = new Point(12, 224);
        btnCalibration.Name = "btnCalibration";
        btnCalibration.Size = new Size(216, 48);
        btnCalibration.TabIndex = 5;
        btnCalibration.Text = "Calibration";
        btnCalibration.UseVisualStyleBackColor = true;
        btnCalibration.Click += btnNav_Click;
        // 
        // btnVideoAnalysis
        // 
        btnVideoAnalysis.Location = new Point(12, 176);
        btnVideoAnalysis.Name = "btnVideoAnalysis";
        btnVideoAnalysis.Size = new Size(216, 48);
        btnVideoAnalysis.TabIndex = 4;
        btnVideoAnalysis.Text = "Video Analysis";
        btnVideoAnalysis.UseVisualStyleBackColor = true;
        btnVideoAnalysis.Click += btnNav_Click;
        // 
        // btnAnalysis
        // 
        btnAnalysis.Location = new Point(12, 128);
        btnAnalysis.Name = "btnAnalysis";
        btnAnalysis.Size = new Size(216, 48);
        btnAnalysis.TabIndex = 3;
        btnAnalysis.Text = "Live Analysis";
        btnAnalysis.UseVisualStyleBackColor = true;
        btnAnalysis.Click += btnNav_Click;
        // 
        // btnDashboard
        // 
        btnDashboard.Location = new Point(12, 80);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Size = new Size(216, 48);
        btnDashboard.TabIndex = 2;
        btnDashboard.Text = "Dashboard";
        btnDashboard.UseVisualStyleBackColor = true;
        btnDashboard.Click += btnNav_Click;
        // 
        // lblSidebarTitle
        // 
        lblSidebarTitle.Location = new Point(24, 24);
        lblSidebarTitle.Name = "lblSidebarTitle";
        lblSidebarTitle.Size = new Size(192, 24);
        lblSidebarTitle.TabIndex = 0;
        lblSidebarTitle.Text = "Biomechanical Engine";
        // 
        // btnLogout
        // 
        btnLogout.Location = new Point(0, 0);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(75, 23);
        btnLogout.TabIndex = 0;
        // 
        // pnlStatus
        // 
        pnlStatus.Controls.Add(lblStatusLang);
        pnlStatus.Controls.Add(lblStatusNetwork);
        pnlStatus.Controls.Add(lblStatusServer);
        pnlStatus.Controls.Add(lblStatusCamera);
        pnlStatus.Controls.Add(lblStatusMemory);
        pnlStatus.Controls.Add(lblStatusFPS);
        pnlStatus.Dock = DockStyle.Bottom;
        pnlStatus.Location = new Point(240, 695);
        pnlStatus.Name = "pnlStatus";
        pnlStatus.Size = new Size(1040, 32);
        pnlStatus.TabIndex = 2;
        // 
        // lblStatusLang
        // 
        lblStatusLang.Dock = DockStyle.Right;
        lblStatusLang.Location = new Point(720, 0);
        lblStatusLang.Name = "lblStatusLang";
        lblStatusLang.Size = new Size(120, 32);
        lblStatusLang.TabIndex = 4;
        lblStatusLang.Text = "English (US)";
        lblStatusLang.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblStatusNetwork
        // 
        lblStatusNetwork.Dock = DockStyle.Right;
        lblStatusNetwork.Location = new Point(840, 0);
        lblStatusNetwork.Name = "lblStatusNetwork";
        lblStatusNetwork.Size = new Size(200, 32);
        lblStatusNetwork.TabIndex = 5;
        lblStatusNetwork.Text = "System Logs | Diagnostics";
        lblStatusNetwork.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblStatusServer
        // 
        lblStatusServer.Dock = DockStyle.Left;
        lblStatusServer.Location = new Point(350, 0);
        lblStatusServer.Name = "lblStatusServer";
        lblStatusServer.Size = new Size(150, 32);
        lblStatusServer.TabIndex = 3;
        lblStatusServer.Text = "Server: Online";
        lblStatusServer.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblStatusCamera
        // 
        lblStatusCamera.Dock = DockStyle.Left;
        lblStatusCamera.Location = new Point(200, 0);
        lblStatusCamera.Name = "lblStatusCamera";
        lblStatusCamera.Size = new Size(150, 32);
        lblStatusCamera.TabIndex = 2;
        lblStatusCamera.Text = "Camera: Connected";
        lblStatusCamera.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblStatusMemory
        // 
        lblStatusMemory.Dock = DockStyle.Left;
        lblStatusMemory.Location = new Point(80, 0);
        lblStatusMemory.Name = "lblStatusMemory";
        lblStatusMemory.Size = new Size(120, 32);
        lblStatusMemory.TabIndex = 1;
        lblStatusMemory.Text = "Memory: 4.2GB";
        lblStatusMemory.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblStatusFPS
        // 
        lblStatusFPS.Dock = DockStyle.Left;
        lblStatusFPS.Location = new Point(0, 0);
        lblStatusFPS.Name = "lblStatusFPS";
        lblStatusFPS.Size = new Size(80, 32);
        lblStatusFPS.TabIndex = 0;
        lblStatusFPS.Text = "FPS: 120";
        lblStatusFPS.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlContent
        // 
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(240, 64);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1040, 631);
        pnlContent.TabIndex = 3;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 727);
        Controls.Add(pnlContent);
        Controls.Add(pnlStatus);
        Controls.Add(pnlSidebar);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(1024, 766);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kinematix Pro - Biomechanical Motion Analysis";
        Load += MainForm_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlUser.ResumeLayout(false);
        pnlSidebar.ResumeLayout(false);
        pnlStatus.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblAppName;
    private System.Windows.Forms.Panel pnlUser;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.Label lblUserAvatar;
    private System.Windows.Forms.Panel pnlSidebar;
    private System.Windows.Forms.Label lblSidebarTitle;
    private System.Windows.Forms.Button btnDashboard;
    private System.Windows.Forms.Button btnAnalysis;
    private System.Windows.Forms.Button btnVideoAnalysis;
    private System.Windows.Forms.Button btnCalibration;
    private System.Windows.Forms.Button btnReports;
    private System.Windows.Forms.Button btnSettings;
    private System.Windows.Forms.Button btnLogout;
    private System.Windows.Forms.Panel pnlStatus;
    private System.Windows.Forms.Label lblStatusFPS;
    private System.Windows.Forms.Label lblStatusMemory;
    private System.Windows.Forms.Label lblStatusCamera;
    private System.Windows.Forms.Label lblStatusServer;
    private System.Windows.Forms.Label lblStatusNetwork;
    private System.Windows.Forms.Label lblStatusLang;
    private System.Windows.Forms.Panel pnlContent;
}
