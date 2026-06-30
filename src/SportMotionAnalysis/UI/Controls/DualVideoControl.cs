using System.ComponentModel;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.UI.Controls;

[DesignerCategory("Code")]
public class DualVideoControl : UserControl
{
    private readonly SplitContainer _splitContainer;
    
    // Left side (Video 1)
    private readonly VideoPlayerControl _videoLeft;
    private readonly Label _lblLeftTitle;
    
    // Right side (Video 2)
    private readonly VideoPlayerControl _videoRight;
    private readonly Label _lblRightTitle;

    public DualVideoControl()
    {
        this.BackColor = AppTheme.Background;
        this.Size = new System.Drawing.Size(800, 400);

        _splitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterWidth = 5,
            BackColor = AppTheme.Surface // لون الفاصل
        };

        // Left Side setup
        var pnlLeft = new Panel { Dock = DockStyle.Fill };
        _lblLeftTitle = new Label 
        { 
            Text = "الفيديو الأول", 
            Dock = DockStyle.Top, 
            Height = 30, 
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter, 
            ForeColor = AppTheme.TextPrimary,
            Font = AppTheme.FontBold(10)
        };
        _videoLeft = new VideoPlayerControl { Dock = DockStyle.Fill };
        pnlLeft.Controls.Add(_videoLeft);
        pnlLeft.Controls.Add(_lblLeftTitle);

        // Right Side setup
        var pnlRight = new Panel { Dock = DockStyle.Fill };
        _lblRightTitle = new Label 
        { 
            Text = "الفيديو الثاني", 
            Dock = DockStyle.Top, 
            Height = 30, 
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter, 
            ForeColor = AppTheme.TextPrimary,
            Font = AppTheme.FontBold(10)
        };
        _videoRight = new VideoPlayerControl { Dock = DockStyle.Fill };
        pnlRight.Controls.Add(_videoRight);
        pnlRight.Controls.Add(_lblRightTitle);

        _splitContainer.Panel1.Controls.Add(pnlLeft);
        _splitContainer.Panel2.Controls.Add(pnlRight);

        this.Controls.Add(_splitContainer);

        // جعل القسمين متساويين في العرض مبدئياً
        this.Load += (s, e) => { _splitContainer.SplitterDistance = this.Width / 2; };
    }

    /// <summary>
    /// تحديث الإطار للفيديو الأول (اليسار)
    /// </summary>
    public void UpdateLeftFrame(Bitmap? bmp)
    {
        _videoLeft.UpdateFrame(bmp);
    }

    /// <summary>
    /// تحديث الإطار للفيديو الثاني (اليمين)
    /// </summary>
    public void UpdateRightFrame(Bitmap? bmp)
    {
        _videoRight.UpdateFrame(bmp);
    }

    /// <summary>
    /// تعيين عنوان الفيديو الأول
    /// </summary>
    public void SetLeftTitle(string title)
    {
        if (_lblLeftTitle.InvokeRequired)
            _lblLeftTitle.BeginInvoke(() => _lblLeftTitle.Text = title);
        else
            _lblLeftTitle.Text = title;
    }

    /// <summary>
    /// تعيين عنوان الفيديو الثاني
    /// </summary>
    public void SetRightTitle(string title)
    {
        if (_lblRightTitle.InvokeRequired)
            _lblRightTitle.BeginInvoke(() => _lblRightTitle.Text = title);
        else
            _lblRightTitle.Text = title;
    }
}
