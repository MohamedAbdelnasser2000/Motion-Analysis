using System.ComponentModel;
using ScottPlot.WinForms;
using SportMotionAnalysis.UI.Themes;
using SportMotionAnalysis.UI.Controls;
using SportMotionAnalysis.Data.Repositories;

namespace SportMotionAnalysis.Forms;


public partial class DashboardForm : Form
{
    private readonly SessionRepository _sessionRepo;
    private readonly AthleteRepository _athleteRepo;
    
    // UI Elements
    private FormsPlot _plotPerformance;
    private DataGridView _gridSessions;
    private FlowLayoutPanel _pnlActiveAthletes;
    private FlowLayoutPanel _pnlSystemEvents;

    public DashboardForm(SessionRepository sessionRepo, AthleteRepository athleteRepo)
    {
        _sessionRepo = sessionRepo;
        _athleteRepo = athleteRepo;
        
        InitializeUI();
        _ = LoadDataAsync();
    }

    private void InitializeUI()
    {
        this.BackColor = AppTheme.Background;
        this.ForeColor = AppTheme.OnSurface;
        this.Font = AppTheme.GetFont();
        this.Padding = new Padding(AppTheme.ContainerPadding);

        // --- Main Layout ---
        TableLayoutPanel mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            Margin = new Padding(0)
        };
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 180F)); // Active Athletes
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F)); // Sessions / Actions
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F)); // Trends / Events

        // 1. Top Span: Active Athletes
        var athletesCard = CreateSectionCard("ACTIVE ATHLETES", out Panel tempActive, true);
        _pnlActiveAthletes = (FlowLayoutPanel)tempActive;
        mainLayout.Controls.Add(athletesCard, 0, 0);
        mainLayout.SetColumnSpan(athletesCard, 2);

        // 2. Middle Left: Recent Sessions
        var sessionsCard = CreateSectionCard("RECENT SESSIONS", out Panel pnlSessionsContent);
        _gridSessions = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = AppTheme.SurfaceContainerLow,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false
        };
        AppTheme.ApplyToControls(new Control.ControlCollection(this) { _gridSessions });
        pnlSessionsContent.Controls.Add(_gridSessions);
        mainLayout.Controls.Add(sessionsCard, 0, 1);

        // 3. Middle Right: Quick Actions
        var actionsCard = CreateSectionCard("QUICK ACTIONS", out Panel pnlActionsContent);
        pnlActionsContent.Controls.Add(CreateQuickAction("New Live Capture", AppTheme.PrimaryContainer, AppTheme.OnPrimary));
        pnlActionsContent.Controls.Add(CreateQuickAction("Batch Video Analysis", AppTheme.SurfaceContainerHighest, AppTheme.OnSurface));
        pnlActionsContent.Controls.Add(CreateQuickAction("Calibration Settings", AppTheme.SurfaceContainerHighest, AppTheme.OnSurface));
        mainLayout.Controls.Add(actionsCard, 1, 1);

        // 4. Bottom Left: Performance Trends
        var trendsCard = CreateSectionCard("PERFORMANCE TRENDS (LAST 30 DAYS)", out Panel pnlTrendsContent);
        _plotPerformance = new FormsPlot { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        //_plotPerformance.Plot.Style.Background(Color.Transparent, Color.Transparent);
        //_plotPerformance.Plot.Style.ColorAxes(AppTheme.OnSurfaceVariant);
        //_plotPerformance.Plot.Style.ColorGrids(AppTheme.OutlineVariant);
        pnlTrendsContent.Controls.Add(_plotPerformance);
        mainLayout.Controls.Add(trendsCard, 0, 2);

        // 5. Bottom Right: System Events
        var eventsCard = CreateSectionCard("SYSTEM EVENT LOG", out Panel tempEvents, true);
        _pnlSystemEvents = (FlowLayoutPanel)tempEvents;
        mainLayout.Controls.Add(eventsCard, 1, 2);

        this.Controls.Add(mainLayout);
    }

    private GlassCardPanel CreateSectionCard(string title, out Panel contentPanel, bool flowLayout = false)
    {
        var card = new GlassCardPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(AppTheme.SpacingSM),
            Padding = new Padding(AppTheme.CardPadding)
        };

        var lblTitle = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 30,
            Font = AppTheme.FontLabel(),
            ForeColor = AppTheme.OnSurfaceVariant,
            TextAlign = ContentAlignment.TopLeft
        };
        card.Controls.Add(lblTitle);

        if (flowLayout)
        {
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = true,
                AutoScroll = true
            };
            contentPanel = flow;
            card.Controls.Add(flow);
        }
        else
        {
            var pnl = new Panel { Dock = DockStyle.Fill };
            contentPanel = pnl;
            card.Controls.Add(pnl);
        }

        contentPanel.BringToFront();
        return card;
    }

    private Button CreateQuickAction(string text, Color backColor, Color foreColor)
    {
        var btn = new Button
        {
            Text = text,
            Height = 48,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, AppTheme.SpacingSM),
            BackColor = backColor,
            ForeColor = foreColor,
            FlatStyle = FlatStyle.Flat,
            Font = AppTheme.GetFont(AppTheme.FontSizeMD, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private Control CreateAthleteCard(string name, string sport, int score)
    {
        var card = new GlassCardPanel
        {
            Width = 200,
            Height = 100,
            Margin = new Padding(0, 0, AppTheme.SpacingMD, 0),
            CardColor = AppTheme.SurfaceContainerHigh
        };

        var lblName = new Label { Text = name, Font = AppTheme.FontBold(), ForeColor = AppTheme.OnSurface, Dock = DockStyle.Top, Height = 24 };
        var lblSport = new Label { Text = sport, Font = AppTheme.FontCaption(), ForeColor = AppTheme.Primary, Dock = DockStyle.Top, Height = 20 };
        var lblScore = new Label { Text = $"Perf. Index: {score}", Font = AppTheme.FontSmall(), ForeColor = AppTheme.OnSurfaceVariant, Dock = DockStyle.Bottom, Height = 24 };

        card.Controls.Add(lblSport);
        card.Controls.Add(lblName);
        card.Controls.Add(lblScore);

        return card;
    }

    private Control CreateEventLogItem(string time, string category, string message, Color color)
    {
        var pnl = new Panel { Width = _pnlSystemEvents.Width - 30, Height = 40, Margin = new Padding(0, 0, 0, AppTheme.SpacingSM) };
        var indicator = new StatusIndicatorControl { IndicatorColor = color, Width = 16, Dock = DockStyle.Left };
        var lblTime = new Label { Text = time, Font = AppTheme.FontCaption(), ForeColor = AppTheme.OnSurfaceVariant, Width = 60, Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleLeft };
        var lblMsg = new Label { Text = message, Font = AppTheme.FontSmall(), ForeColor = AppTheme.OnSurface, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        
        pnl.Controls.Add(lblMsg);
        pnl.Controls.Add(lblTime);
        pnl.Controls.Add(indicator);
        return pnl;
    }

    private async Task LoadDataAsync()
    {
        try
        {
            var sessions = await _sessionRepo.GetAllAsync();
            var athletes = await _athleteRepo.GetAllAsync();

            this.BeginInvoke(() =>
            {
                // 1. Populate Athletes
                foreach (var a in athletes.Take(5))
                {
                    _pnlActiveAthletes.Controls.Add(CreateAthleteCard(a.Name, "Sprinting", 94)); // Mock data
                }

                // 2. Populate Sessions Grid
                var gridData = sessions.Select(s => new {
                    ID = s.Id,
                    Subject = s.Athlete?.Name ?? "Unknown",
                    Profile = "Sprint",
                    Date = s.RecordedAt.ToString("MMM dd, yyyy"),
                    Status = s.Score > 90 ? "Validated" : "Pending",
                    Score = s.Score > 0 ? $"{s.Score:F1}" : "-"
                }).OrderByDescending(x => x.Date).ToList();
                _gridSessions.DataSource = gridData;

                // 3. Populate Chart
                var recentSessions = sessions.Where(s => s.Score > 0).OrderBy(s => s.RecordedAt).Take(15).ToList();
                if (recentSessions.Count > 0)
                {
                    double[] xs = Enumerable.Range(1, recentSessions.Count).Select(i => (double)i).ToArray();
                    double[] ys = recentSessions.Select(s => (double)s.Score.Value).ToArray();
                    
                    _plotPerformance.Plot.Clear();
                    var bar = _plotPerformance.Plot.Add.Bars(xs, ys);
                    // set colors properly in newer scottplot or leave default blue
                    _plotPerformance.Plot.Axes.Margins(bottom: 0);
                    _plotPerformance.Refresh();
                }

                // 4. Populate Event Log
                _pnlSystemEvents.Controls.Add(CreateEventLogItem("14:32", "INFO", "Session JD-042 Validated", AppTheme.Secondary));
                _pnlSystemEvents.Controls.Add(CreateEventLogItem("14:28", "WARN", "Camera 2 FPS dropped (118fps)", AppTheme.Tertiary));
                _pnlSystemEvents.Controls.Add(CreateEventLogItem("14:15", "INFO", "Database Backup Complete", AppTheme.Secondary));
            });
        }
        catch
        {
            // Handle error silently or log
        }
    }
}
