using System.ComponentModel;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Data.Repositories;
using SportMotionAnalysis.UI.Themes;
using SportMotionAnalysis.Core.Interfaces;

namespace SportMotionAnalysis.Forms;

[DesignerCategory("Code")]
public partial class AthleteForm : Form
{
    private readonly AthleteRepository _athleteRepo;
    private readonly IAuthService _authService;
    private List<Athlete> _athletes = new();

    private DataGridView _dgvAthletes;
    private TextBox _txtName;
    private NumericUpDown _numAge;
    private NumericUpDown _numWeight;
    private NumericUpDown _numHeight;
    private Button _btnSave;
    private Button _btnRefresh;

    public AthleteForm(AthleteRepository athleteRepo, IAuthService authService)
    {
        _athleteRepo = athleteRepo;
        _authService = authService;
        InitializeComponent();
        SetupUI();
    }

    private void InitializeComponent()
    {
        this.Text = "الرياضيين";
        this.Size = new Size(1000, 700);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = AppTheme.Background;
    }

    private void SetupUI()
    {
        var mainPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        
        mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));

        // Panel: Form Input
        var pnlInput = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
        
        var lblTitle = new Label { Text = "إضافة رياضي جديد", Font = AppTheme.FontBold(14), ForeColor = AppTheme.TextLight, Dock = DockStyle.Top, Height = 40 };
        pnlInput.Controls.Add(lblTitle);

        var pnlForm = new FlowLayoutPanel { Dock = DockStyle.Top, FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false };
        
        _txtName = CreateTextBox("الاسم");
        _numAge = CreateNumeric("العمر", 10, 100);
        _numWeight = CreateNumeric("الوزن (كجم)", 30, 200);
        _numHeight = CreateNumeric("الطول (سم)", 100, 250);

        pnlForm.Controls.Add(CreateLabel("الاسم:"));
        pnlForm.Controls.Add(_txtName);
        pnlForm.Controls.Add(CreateLabel("العمر:"));
        pnlForm.Controls.Add(_numAge);
        pnlForm.Controls.Add(CreateLabel("الوزن (كجم):"));
        pnlForm.Controls.Add(_numWeight);
        pnlForm.Controls.Add(CreateLabel("الطول (سم):"));
        pnlForm.Controls.Add(_numHeight);

        _btnSave = new Button { Text = "حفظ", Width = 200, Height = 40, Margin = new Padding(0, 20, 0, 0) };
        AppTheme.ApplyPrimaryButton(_btnSave);
        _btnSave.Click += BtnSave_Click;
        pnlForm.Controls.Add(_btnSave);

        pnlInput.Controls.Add(pnlForm);
        mainPanel.Controls.Add(pnlInput, 0, 0);

        // Panel: Grid Data
        var pnlData = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
        
        var lblDataTitle = new Label { Text = "قائمة الرياضيين", Font = AppTheme.FontBold(14), ForeColor = AppTheme.TextLight, Dock = DockStyle.Top, Height = 40 };
        pnlData.Controls.Add(lblDataTitle);

        _dgvAthletes = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = AppTheme.Surface,
            ForeColor = Color.Black
        };
        pnlData.Controls.Add(_dgvAthletes);

        _btnRefresh = new Button { Text = "تحديث", Width = 100, Height = 40, Dock = DockStyle.Bottom };
        AppTheme.ApplySecondaryButton(_btnRefresh);
        _btnRefresh.Click += async (s, e) => await LoadDataAsync();
        pnlData.Controls.Add(_btnRefresh);

        mainPanel.Controls.Add(pnlData, 1, 0);
        this.Controls.Add(mainPanel);
    }

    private Label CreateLabel(string text) => new Label { Text = text, ForeColor = AppTheme.TextLight, Font = AppTheme.FontRegular(11), Margin = new Padding(0, 10, 0, 5) };
    private TextBox CreateTextBox(string placeholder) => new TextBox { Width = 200, Font = AppTheme.FontRegular(11) };
    private NumericUpDown CreateNumeric(string placeholder, int min, int max) => new NumericUpDown { Width = 200, Minimum = min, Maximum = max, Value = min, Font = AppTheme.FontRegular(11) };

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var currentUserId = _authService.CurrentUser?.Id ?? 1;
        _athletes = await _athleteRepo.GetWithSessionCountAsync(currentUserId);
        
        _dgvAthletes.DataSource = null;
        _dgvAthletes.DataSource = _athletes.Select(a => new
        {
            الرقم = a.Id,
            الاسم = a.Name,
            العمر = a.Age,
            الوزن = a.Weight,
            الطول = a.Height,
            عدد_الجلسات = a.Sessions?.Count ?? 0,
            تاريخ_التسجيل = a.CreatedAt.ToString("yyyy-MM-dd")
        }).ToList();
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtName.Text))
        {
            MessageBox.Show("يرجى إدخال اسم الرياضي", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var athlete = new Athlete
            {
                Name = _txtName.Text,
                Age = (int)_numAge.Value,
                Weight = (float)_numWeight.Value,
                Height = (float)_numHeight.Value,
                UserId = _authService.CurrentUser?.Id ?? 1,
                CreatedAt = DateTime.UtcNow
            };

            await _athleteRepo.AddAsync(athlete);
            MessageBox.Show("تم حفظ الرياضي بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            // Clear form
            _txtName.Text = string.Empty;
            _numAge.Value = _numAge.Minimum;
            _numWeight.Value = _numWeight.Minimum;
            _numHeight.Value = _numHeight.Minimum;

            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"حدث خطأ أثناء الحفظ:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
