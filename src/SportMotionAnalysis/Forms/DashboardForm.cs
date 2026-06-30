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
    private Label _lblTotalSessions;
    private Label _lblTotalAthletes;
    private Label _lblAvgScore;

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

        var pnlChart = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
        _plot = new FormsPlot { Dock = DockStyle.Fill };
        pnlChart.Controls.Add(_plot);

        this.Controls.Add(pnlChart);
        this.Controls.Add(pnlCards);
        this.Controls.Add(lblTitle);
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
            });
        }
        catch { }
    }
}
