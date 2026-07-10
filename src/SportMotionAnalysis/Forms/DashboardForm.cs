using System.ComponentModel;
using ScottPlot.WinForms;
using SportMotionAnalysis.UI.Themes;

using System.Linq;
using SportMotionAnalysis.Data.Repositories;

namespace SportMotionAnalysis.Forms;

[DesignerCategory("Code")]
public partial class DashboardForm : Form
{
    private FormsPlot _plot;
    private readonly SessionRepository _sessionRepo;
    private readonly AthleteRepository _athleteRepo;

    // UI Controls
    private Label _lblTotalSessions = null!;
    private Label _lblTotalAthletes = null!;
    private Label _lblAvgScore = null!;
    private DataGridView _gridSessions = null!;
    private ComboBox _cmbFilterMovement = null!;
    private TextBox _txtSearch = null!;
    private Label _lblSystemHealth = null!;
    private Button _btnExport = null!;

    public DashboardForm(SessionRepository sessionRepo, AthleteRepository athleteRepo)
    {
        _sessionRepo = sessionRepo;
        _athleteRepo = athleteRepo;
        SetupUI();
        _ = LoadRealDataAsync();
    }

    private void SetupUI()
    {
        this.Text = "لوحة التحكم الرئيسية";
        this.Size = new System.Drawing.Size(1000, 700);
        this.BackColor = AppTheme.Background;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;

        var lblTitle = new Label 
        { 
            Text = "الإحصائيات والأداء", 
            Dock = DockStyle.Top, 
            Height = 50, 
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter, 
            Font = AppTheme.FontBold(16), 
            ForeColor = AppTheme.Primary 
        };

        var pnlCards = new FlowLayoutPanel 
        { 
            Dock = DockStyle.Top, 
            Height = 120, 
            Padding = new Padding(20), 
            WrapContents = false 
        };
        var cardSessions = CreateStatCard("إجمالي الجلسات", "0");
        _lblTotalSessions = (Label)cardSessions.Controls[1]; // LabelVal is added first (bottom)
        
        var cardAthletes = CreateStatCard("عدد الرياضيين", "0");
        _lblTotalAthletes = (Label)cardAthletes.Controls[1];
        
        var cardScore = CreateStatCard("متوسط الأداء (التوافق)", "0%");
        _lblAvgScore = (Label)cardScore.Controls[1];

        pnlCards.Controls.Add(cardSessions);
        pnlCards.Controls.Add(cardAthletes);
        pnlCards.Controls.Add(cardScore);

        // Filters Panel
        var pnlFilters = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(20, 10, 20, 10) };
        _txtSearch = new TextBox { Width = 200, Dock = DockStyle.Right, Margin = new Padding(10, 0, 10, 0), PlaceholderText = "بحث..." };
        _cmbFilterMovement = new ComboBox { Width = 150, Dock = DockStyle.Right, DropDownStyle = ComboBoxStyle.DropDownList };
        _btnExport = new Button { Text = "تصدير البيانات", Width = 120, Dock = DockStyle.Left };
        AppTheme.ApplySecondaryButton(_btnExport);
        _lblSystemHealth = new Label { Text = "حالة النظام: مستقر", Dock = DockStyle.Left, AutoSize = true, ForeColor = AppTheme.StatusGreen, Padding = new Padding(10, 5, 0, 0) };

        pnlFilters.Controls.Add(_lblSystemHealth);
        pnlFilters.Controls.Add(_btnExport);
        pnlFilters.Controls.Add(_txtSearch);
        pnlFilters.Controls.Add(new Label { Text = "بحث:", Dock = DockStyle.Right, AutoSize = true, Padding = new Padding(0, 5, 0, 0) });
        pnlFilters.Controls.Add(_cmbFilterMovement);
        pnlFilters.Controls.Add(new Label { Text = "نوع الحركة:", Dock = DockStyle.Right, AutoSize = true, Padding = new Padding(0, 5, 0, 0) });

        var splitContainer = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterWidth = 5 };
        
        var pnlChart = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        _plot = new FormsPlot { Dock = DockStyle.Fill };
        pnlChart.Controls.Add(_plot);

        var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        _gridSessions = new DataGridView 
        { 
            Dock = DockStyle.Fill, 
            AllowUserToAddRows = false, 
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = AppTheme.Surface,
            BorderStyle = BorderStyle.None
        };
        pnlGrid.Controls.Add(_gridSessions);

        splitContainer.Panel1.Controls.Add(pnlChart);
        splitContainer.Panel2.Controls.Add(pnlGrid);

        this.Controls.Add(splitContainer);
        this.Controls.Add(pnlFilters);
        this.Controls.Add(pnlCards);
        this.Controls.Add(lblTitle);
        
        this.Load += (s, e) => { splitContainer.SplitterDistance = splitContainer.Height / 2; };
    }

    private Panel CreateStatCard(string title, string value)
    {
        var pnl = new Panel { Width = 200, Height = 80, BackColor = AppTheme.Surface, Margin = new Padding(10) };
        var lblVal = new Label 
        { 
            Text = value, 
            Dock = DockStyle.Bottom, 
            Height = 50, 
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter, 
            Font = AppTheme.FontBold(20), 
            ForeColor = AppTheme.Accent 
        };
        var lblTitle = new Label 
        { 
            Text = title, 
            Dock = DockStyle.Top, 
            Height = 30, 
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter, 
            Font = AppTheme.FontRegular(12), 
            ForeColor = AppTheme.TextSecondary 
        };
        
        pnl.Controls.Add(lblTitle);
        pnl.Controls.Add(lblVal);
        return pnl;
    }

    private async Task LoadRealDataAsync()
    {
        try
        {
            var sessions = await _sessionRepo.GetAllAsync();
            var athletes = await _athleteRepo.GetAllAsync();

            int totalSessions = sessions.Count;
            int totalAthletes = athletes.Count;
            double avgScore = sessions.Any(s => s.Score > 0) 
                ? sessions.Where(s => s.Score > 0).Average(s => (double)s.Score.Value) 
                : 0;

            this.BeginInvoke(() =>
            {
                _lblTotalSessions.Text = totalSessions.ToString();
                _lblTotalAthletes.Text = totalAthletes.ToString();
                _lblAvgScore.Text = $"{avgScore:F1}%";

                // تحديث الرسم البياني 
                var recentSessions = sessions.Where(s => s.Score > 0)
                                             .OrderBy(s => s.RecordedAt)
                                             .Take(20)
                                             .ToList();
                
                if (recentSessions.Count > 0)
                {
                    double[] xs = Enumerable.Range(1, recentSessions.Count).Select(i => (double)i).ToArray();
                    double[] ys = recentSessions.Select(s => (double)s.Score.Value).ToArray();
                    
                    _plot.Plot.Clear();
                    var scatter = _plot.Plot.Add.Scatter(xs, ys);
                    scatter.LineWidth = 3;
                    
                    _plot.Plot.Title("تطور الأداء في الجلسات الأخيرة");
                    _plot.Plot.XLabel("الجلسة");
                    _plot.Plot.YLabel("الأداء %");
                    _plot.Refresh();
                }

                // تحديث الجدول
                var gridData = sessions.Select(s => new {
                    الرقم = s.Id,
                    الرياضي = s.Athlete?.Name ?? "غير محدد",
                    الحركة = s.MovementType.ToString(),
                    الأداء = s.Score > 0 ? $"{s.Score:F1}%" : "-",
                    التاريخ = s.RecordedAt.ToString("yyyy/MM/dd HH:mm")
                }).OrderByDescending(x => x.التاريخ).ToList();
                
                _gridSessions.DataSource = gridData;
                
                // ملء الفلاتر
                var movements = sessions.Select(s => s.MovementType.ToString()).Distinct().ToList();
                movements.Insert(0, "الكل");
                _cmbFilterMovement.DataSource = movements;
            });
        }
        catch (Exception ex)
        {
            this.BeginInvoke(() => {
                _lblSystemHealth.Text = "حالة النظام: خطأ في الاتصال";
                _lblSystemHealth.ForeColor = AppTheme.StatusRed;
            });
        }
    }
}
