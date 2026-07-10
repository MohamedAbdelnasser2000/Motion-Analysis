namespace SportMotionAnalysis.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStrip toolStrip1;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel statusLabelUser;
    private System.Windows.Forms.ToolStripStatusLabel statusLabelReady;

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
        this.pnlSidebar = new System.Windows.Forms.Panel();
        this.lblUser = new System.Windows.Forms.Label();
        this.lblVersion = new System.Windows.Forms.Label();
        this.btnLogout = new System.Windows.Forms.Button();
        this.btnDashboard = new System.Windows.Forms.Button();
        this.btnAnalysis = new System.Windows.Forms.Button();
        this.btnVideoAnalysis = new System.Windows.Forms.Button();
        this.btnCalibration = new System.Windows.Forms.Button();
        this.btnReports = new System.Windows.Forms.Button();
        this.btnAthletes = new System.Windows.Forms.Button();
        this.pnlContent = new System.Windows.Forms.Panel();
        
        this.menuStrip1 = new System.Windows.Forms.MenuStrip();
        this.toolStrip1 = new System.Windows.Forms.ToolStrip();
        this.statusStrip1 = new System.Windows.Forms.StatusStrip();
        this.statusLabelReady = new System.Windows.Forms.ToolStripStatusLabel();
        this.statusLabelUser = new System.Windows.Forms.ToolStripStatusLabel();
        
        this.pnlSidebar.SuspendLayout();
        this.statusStrip1.SuspendLayout();
        this.SuspendLayout();
        //
        // menuStrip1
        //
        this.menuStrip1.Location = new System.Drawing.Point(0, 0);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new System.Drawing.Size(984, 24);
        this.menuStrip1.TabIndex = 2;
        this.menuStrip1.Text = "menuStrip1";
        //
        // toolStrip1
        //
        this.toolStrip1.Location = new System.Drawing.Point(0, 24);
        this.toolStrip1.Name = "toolStrip1";
        this.toolStrip1.Size = new System.Drawing.Size(984, 25);
        this.toolStrip1.TabIndex = 3;
        this.toolStrip1.Text = "toolStrip1";
        //
        // statusStrip1
        //
        this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabelReady,
            this.statusLabelUser});
        this.statusStrip1.Location = new System.Drawing.Point(0, 539);
        this.statusStrip1.Name = "statusStrip1";
        this.statusStrip1.Size = new System.Drawing.Size(984, 22);
        this.statusStrip1.TabIndex = 4;
        this.statusStrip1.Text = "statusStrip1";
        //
        // statusLabelReady
        //
        this.statusLabelReady.Name = "statusLabelReady";
        this.statusLabelReady.Size = new System.Drawing.Size(39, 17);
        this.statusLabelReady.Text = "جاهز";
        //
        // statusLabelUser
        //
        this.statusLabelUser.Name = "statusLabelUser";
        this.statusLabelUser.Size = new System.Drawing.Size(10, 17);
        this.statusLabelUser.Text = " ";
        // 
        // 
        // pnlSidebar
        // 
        this.pnlSidebar.Controls.Add(this.btnAthletes);
        this.pnlSidebar.Controls.Add(this.btnCalibration);
        this.pnlSidebar.Controls.Add(this.btnReports);
        this.pnlSidebar.Controls.Add(this.btnVideoAnalysis);
        this.pnlSidebar.Controls.Add(this.btnAnalysis);
        this.pnlSidebar.Controls.Add(this.btnDashboard);
        this.pnlSidebar.Controls.Add(this.btnLogout);
        this.pnlSidebar.Controls.Add(this.lblVersion);
        this.pnlSidebar.Controls.Add(this.lblUser);
        this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Right;
        this.pnlSidebar.Location = new System.Drawing.Point(784, 49);
        this.pnlSidebar.Name = "pnlSidebar";
        this.pnlSidebar.Size = new System.Drawing.Size(200, 490);
        this.pnlSidebar.TabIndex = 0;
        // 
        // lblUser
        // 
        this.lblUser.AutoSize = true;
        this.lblUser.Location = new System.Drawing.Point(20, 20);
        this.lblUser.Name = "lblUser";
        this.lblUser.Size = new System.Drawing.Size(43, 15);
        this.lblUser.TabIndex = 0;
        this.lblUser.Text = "مستخدم";
        // 
        // btnDashboard
        // 
        this.btnDashboard.Location = new System.Drawing.Point(10, 80);
        this.btnDashboard.Name = "btnDashboard";
        this.btnDashboard.Size = new System.Drawing.Size(180, 40);
        this.btnDashboard.TabIndex = 3;
        this.btnDashboard.Text = "لوحة التحكم";
        this.btnDashboard.UseVisualStyleBackColor = true;
        this.btnDashboard.Click += new System.EventHandler(this.btnNav_Click);
        // 
        // btnAnalysis
        // 
        this.btnAnalysis.Location = new System.Drawing.Point(10, 130);
        this.btnAnalysis.Name = "btnAnalysis";
        this.btnAnalysis.Size = new System.Drawing.Size(180, 40);
        this.btnAnalysis.TabIndex = 4;
        this.btnAnalysis.Text = "التحليل المباشر";
        this.btnAnalysis.UseVisualStyleBackColor = true;
        this.btnAnalysis.Click += new System.EventHandler(this.btnNav_Click);
        // 
        // btnVideoAnalysis
        // 
        this.btnVideoAnalysis.Location = new System.Drawing.Point(10, 180);
        this.btnVideoAnalysis.Name = "btnVideoAnalysis";
        this.btnVideoAnalysis.Size = new System.Drawing.Size(180, 40);
        this.btnVideoAnalysis.TabIndex = 5;
        this.btnVideoAnalysis.Text = "تحليل فيديو مسجل";
        this.btnVideoAnalysis.UseVisualStyleBackColor = true;
        this.btnVideoAnalysis.Click += new System.EventHandler(this.btnNav_Click);
        // 
        // btnCalibration
        // 
        this.btnCalibration.Location = new System.Drawing.Point(10, 230);
        this.btnCalibration.Name = "btnCalibration";
        this.btnCalibration.Size = new System.Drawing.Size(180, 40);
        this.btnCalibration.TabIndex = 6;
        this.btnCalibration.Text = "المعايرة (المرجع)";
        this.btnCalibration.UseVisualStyleBackColor = true;
        this.btnCalibration.Click += new System.EventHandler(this.btnNav_Click);
        // 
        // btnReports
        // 
        this.btnReports.Location = new System.Drawing.Point(10, 280);
        this.btnReports.Name = "btnReports";
        this.btnReports.Size = new System.Drawing.Size(180, 40);
        this.btnReports.TabIndex = 7;
        this.btnReports.Text = "التقارير والتصدير";
        this.btnReports.UseVisualStyleBackColor = true;
        this.btnReports.Click += new System.EventHandler(this.btnNav_Click);
        // 
        // btnAthletes
        // 
        this.btnAthletes.Location = new System.Drawing.Point(10, 330);
        this.btnAthletes.Name = "btnAthletes";
        this.btnAthletes.Size = new System.Drawing.Size(180, 40);
        this.btnAthletes.TabIndex = 8;
        this.btnAthletes.Text = "الرياضيين";
        this.btnAthletes.UseVisualStyleBackColor = true;
        this.btnAthletes.Click += new System.EventHandler(this.btnNav_Click);
        // 
        // lblVersion
        // 
        this.lblVersion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.lblVersion.AutoSize = true;
        this.lblVersion.Location = new System.Drawing.Point(20, 520);
        this.lblVersion.Name = "lblVersion";
        this.lblVersion.Size = new System.Drawing.Size(31, 15);
        this.lblVersion.TabIndex = 1;
        this.lblVersion.Text = "v1.0";
        // 
        // btnLogout
        // 
        this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLogout.Location = new System.Drawing.Point(10, 470);
        this.btnLogout.Name = "btnLogout";
        this.btnLogout.Size = new System.Drawing.Size(180, 40);
        this.btnLogout.TabIndex = 2;
        this.btnLogout.Text = "تسجيل خروج";
        this.btnLogout.UseVisualStyleBackColor = true;
        this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
        // 
        // pnlContent
        // 
        this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlContent.Location = new System.Drawing.Point(0, 49);
        this.pnlContent.Name = "pnlContent";
        this.pnlContent.Size = new System.Drawing.Size(784, 490);
        this.pnlContent.TabIndex = 1;
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(984, 561);
        this.Controls.Add(this.pnlContent);
        this.Controls.Add(this.pnlSidebar);
        this.Controls.Add(this.statusStrip1);
        this.Controls.Add(this.toolStrip1);
        this.Controls.Add(this.menuStrip1);
        this.MainMenuStrip = this.menuStrip1;
        this.MinimumSize = new System.Drawing.Size(1000, 700);
        this.Name = "MainForm";
        this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "نظام تحليل الحركة الرياضية";
        this.Load += new System.EventHandler(this.MainForm_Load);
        this.pnlSidebar.ResumeLayout(false);
        this.pnlSidebar.PerformLayout();
        this.statusStrip1.ResumeLayout(false);
        this.statusStrip1.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Panel pnlSidebar;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.Label lblVersion;
    private System.Windows.Forms.Button btnLogout;
    private System.Windows.Forms.Button btnDashboard;
    private System.Windows.Forms.Button btnAnalysis;
    private System.Windows.Forms.Button btnVideoAnalysis;
    private System.Windows.Forms.Button btnCalibration;
    private System.Windows.Forms.Button btnReports;
    private System.Windows.Forms.Button btnAthletes;
    private System.Windows.Forms.Panel pnlContent;
}
