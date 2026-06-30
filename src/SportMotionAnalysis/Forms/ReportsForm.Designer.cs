// Required by WinForms partial class
namespace SportMotionAnalysis.Forms;

public partial class ReportsForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 620);
        this.Name = "ReportsForm";
        this.Text = "إنشاء التقارير";
        this.ResumeLayout(false);
    }
}
