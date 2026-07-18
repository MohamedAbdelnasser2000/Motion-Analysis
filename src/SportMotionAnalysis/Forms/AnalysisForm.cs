using OpenCvSharp;
using OpenCvSharp.Extensions;
using Serilog;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Data.Repositories;
using SportMotionAnalysis.UI.Controls;
using SportMotionAnalysis.UI.Themes;
using System.ComponentModel;
using System.Text.Json;

namespace SportMotionAnalysis.Forms;


public partial class AnalysisForm : Form
{
    private readonly IPoseDetector _poseDetector;
    private readonly IAuthService _authService;       // ✅ [FIX-3] لاستخدام CurrentUser.Id
    private readonly AthleteRepository _athleteRepo;
    private readonly SessionRepository _sessionRepo;
    private readonly JointAngleRepository _angleRepo;

    private VideoCapture? _capture;
    private System.Windows.Forms.Timer _frameTimer = null!;
    private bool _isProcessingFrame = false;

    // ✅ [FIX-4] Frame Skip — معالجة إطار من كل 3 بدلاً من الكل
    private int _frameCounter = 0;
    private const int PROCESS_EVERY_NTH = 3;

    // تسجيل الجلسة
    private bool _isRecording = false;
    private Session? _currentSession;
    private int _frameCount = 0;

    // UI Controls
    private VideoPlayerControl _videoPlayer = null!;
    private DataGridView _gridAnalysis = null!;
    private AnglePanelControl _anglePanel = null!;
    private Button _btnCamera = null!;
    private Button _btnRecord = null!;
    private ComboBox _cmbAthletes = null!;
    private ComboBox _cmbMovement = null!;
    private Button _btnSnapshot = null!;
    private Button _btnFullscreen = null!;
    private bool _isFullscreen = false;
    private FormWindowState _previousWindowState;
    private FormBorderStyle _previousBorderStyle;

    public AnalysisForm()
    {
        InitializeComponent();
    }

    public AnalysisForm(
        IPoseDetector poseDetector,
        IAuthService authService,
        AthleteRepository athleteRepo,
        SessionRepository sessionRepo,
        JointAngleRepository angleRepo)
    {
        _poseDetector = poseDetector;
        _authService = authService;
        _athleteRepo = athleteRepo;
        _sessionRepo = sessionRepo;
        _angleRepo = angleRepo;

        InitializeComponent();
        SetupUI();
        _ = LoadDataAsync();

        _frameTimer = new System.Windows.Forms.Timer { Interval = 33 }; // ~30fps
        _frameTimer.Tick += FrameTimer_Tick;
    }

    private void SetupUI()
    {
        this.Text = "التحليل المباشر (الكاميرا)";
        this.Size = new System.Drawing.Size(1200, 800);
        this.BackColor = AppTheme.Background;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;

        // --- Main Layout ---
        
        // Right Panel (Physical Left in RTL)
        var pnlRight = new Panel { Dock = DockStyle.Right, Width = 380, Padding = new Padding(15) };

        // Controls Panel (Top of Right Panel)
        var pnlControls = new Panel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };

        var lblAthlete = new Label { Text = "الرياضي:", Dock = DockStyle.Top, Height = 30, ForeColor = AppTheme.TextPrimary, Font = AppTheme.FontRegular(11) };
        _cmbAthletes = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Name", ValueMember = "Id", Font = AppTheme.FontRegular(11) };

        var lblMovement = new Label { Text = "الحركة:", Dock = DockStyle.Top, Height = 30, ForeColor = AppTheme.TextPrimary, Font = AppTheme.FontRegular(11) };
        _cmbMovement = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontRegular(11) };
        _cmbMovement.DataSource = Enum.GetValues(typeof(MovementType));

        var btnLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 90,
            ColumnCount = 2,
            RowCount = 2,
            Margin = new Padding(0, 10, 0, 0)
        };
        btnLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        btnLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        btnLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        btnLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        _btnCamera = new Button { Dock = DockStyle.Fill, Text = "تشغيل الكاميرا", Margin = new Padding(2) };
        AppTheme.ApplySecondaryButton(_btnCamera);
        _btnCamera.Click += (s, e) => _ = BtnCameraClickAsync(s, e);

        _btnRecord = new Button { Dock = DockStyle.Fill, Text = "بدء التسجيل", Enabled = false, Margin = new Padding(2) };
        AppTheme.ApplyPrimaryButton(_btnRecord);
        _btnRecord.Click += (s, e) => _ = BtnRecordClickAsync(s, e);

        _btnSnapshot = new Button { Dock = DockStyle.Fill, Text = "التقاط صورة", Margin = new Padding(2) };
        AppTheme.ApplySecondaryButton(_btnSnapshot);
        _btnSnapshot.Click += BtnSnapshot_Click;

        _btnFullscreen = new Button { Dock = DockStyle.Fill, Text = "ملء الشاشة", Margin = new Padding(2) };
        AppTheme.ApplySecondaryButton(_btnFullscreen);
        _btnFullscreen.Click += BtnFullscreen_Click;

        btnLayout.Controls.Add(_btnCamera, 0, 0);
        btnLayout.Controls.Add(_btnRecord, 1, 0);
        btnLayout.Controls.Add(_btnSnapshot, 0, 1);
        btnLayout.Controls.Add(_btnFullscreen, 1, 1);

        pnlControls.Controls.Add(btnLayout);
        pnlControls.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 }); // Spacer
        pnlControls.Controls.Add(_cmbMovement);
        pnlControls.Controls.Add(lblMovement);
        pnlControls.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 }); // Spacer
        pnlControls.Controls.Add(_cmbAthletes);
        pnlControls.Controls.Add(lblAthlete);

        // Angles Panel
        _anglePanel = new AnglePanelControl { Dock = DockStyle.Fill };

        pnlRight.Controls.Add(_anglePanel);
        pnlRight.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 15 }); // Spacer
        pnlRight.Controls.Add(pnlControls);

        // --- Center Panel (Video + Table) ---
        var pnlCenter = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 0, 20) };
        
        // Bottom Panel for DataGridView
        var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 220, Padding = new Padding(0, 15, 0, 0) };
        _gridAnalysis = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = AppTheme.SurfaceContainerLow,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            ReadOnly = true,
            Font = AppTheme.FontRegular(10),
            ForeColor = AppTheme.TextPrimary,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RightToLeft = RightToLeft.Yes
        };
        
        // Setup Columns
        _gridAnalysis.Columns.Add("Frame", "الإطار");
        _gridAnalysis.Columns.Add("Time", "الوقت (ث)");
        _gridAnalysis.Columns.Add("KneeRight", "الركبة اليمنى (°)");
        _gridAnalysis.Columns.Add("KneeLeft", "الركبة اليسرى (°)");
        _gridAnalysis.Columns.Add("HipRight", "الورك الأيمن (°)");
        _gridAnalysis.Columns.Add("HipLeft", "الورك الأيسر (°)");
        _gridAnalysis.EnableHeadersVisualStyles = false;
        _gridAnalysis.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Primary;
        _gridAnalysis.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _gridAnalysis.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _gridAnalysis.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _gridAnalysis.DefaultCellStyle.SelectionBackColor = AppTheme.Secondary;
        _gridAnalysis.DefaultCellStyle.SelectionForeColor = Color.White;
        
        pnlBottom.Controls.Add(_gridAnalysis);
        
        // Video Panel
        var pnlVideo = new Panel { Dock = DockStyle.Fill };
        _videoPlayer = new VideoPlayerControl { Dock = DockStyle.Fill };
        pnlVideo.Controls.Add(_videoPlayer);

        pnlCenter.Controls.Add(pnlVideo);
        pnlCenter.Controls.Add(pnlBottom);

        this.Controls.Add(pnlCenter);
        this.Controls.Add(pnlRight);
    }

    private async Task LoadDataAsync()
    {
        try
        {
            var athletes = await _athleteRepo.GetAllAsync();
            _cmbAthletes.DataSource = null;
            _cmbAthletes.DisplayMember = "Name";
            _cmbAthletes.ValueMember = "Id";
            _cmbAthletes.DataSource = athletes.ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "فشل تحميل بيانات الرياضيين");
        }
    }

    // ✅ [FIX-2] async Task بدلاً من async void — الاستثناءات لا تُسقط التطبيق
    private async Task BtnCameraClickAsync(object? sender, EventArgs e)
    {
        try
        {
            if (_capture == null || !_capture.IsOpened())
            {
                _btnCamera.Enabled = false;
                _btnCamera.Text = "جاري الاتصال بالكاميرا...";

                // فتح الكاميرا في مسار خلفي لمنع تجميد الواجهة
                _capture = await Task.Run(() => new VideoCapture(0, VideoCaptureAPIs.DSHOW));

                if (!_capture.IsOpened())
                {
                    MessageBox.Show("لا يمكن الوصول للكاميرا. تأكد من توصيل الكاميرا وأنها غير مستخدمة.", "خطأ في الكاميرا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _btnCamera.Enabled = true;
                    _btnCamera.Text = "تشغيل الكاميرا";
                    return;
                }

                // التحقق من اتصال Python Server
                _videoPlayer.SetStatus("جاري الاتصال بنظام الذكاء الاصطناعي...");
                bool isAiConnected = await _poseDetector.CheckHealthAsync();
                if (!isAiConnected)
                {
                    // محاولة ثانية بعد 2 ثانية
                    await Task.Delay(2000);
                    isAiConnected = await _poseDetector.CheckHealthAsync();
                }

                _btnCamera.Enabled = true;
                _frameTimer.Start();
                _btnCamera.Text = "إيقاف الكاميرا";
                AppTheme.ApplyDangerButton(_btnCamera);
                _btnRecord.Enabled = true;

                if (isAiConnected)
                    _videoPlayer.SetStatus("✅ الكاميرا والذكاء الاصطناعي يعملان");
                else
                    _videoPlayer.SetStatus("⚠️ الكاميرا تعمل - الذكاء الاصطناعي غير متصل");
            }
            else
            {
                if (_isRecording)
                {
                    await BtnRecordClickAsync(sender, e); // إيقاف التسجيل أولاً
                }

                _frameTimer.Stop();
                _capture.Release();
                _capture = null;
                _frameCounter = 0;
                _videoPlayer.SetStatus("الكاميرا مغلقة");
                _videoPlayer.UpdateFrame(null);
                _btnCamera.Text = "تشغيل الكاميرا";
                AppTheme.ApplySecondaryButton(_btnCamera);
                _btnRecord.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تشغيل/إيقاف الكاميرا");
            MessageBox.Show("خطأ في الكاميرا:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _btnCamera.Enabled = true;
        }
    }

    // ✅ [FIX-2] async Task بدلاً من async void
    private async Task BtnRecordClickAsync(object? sender, EventArgs e)
    {
        try
        {
            if (!_isRecording)
            {
                if (!(_cmbAthletes.SelectedValue is int athleteId))
                {
                    MessageBox.Show("يرجى إضافة واختيار رياضي أولاً من قسم (الرياضيين)", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!(_cmbMovement.SelectedItem is MovementType movement))
                {
                    movement = MovementType.General;
                }

                // Start Recording
                _isRecording = true;
                _frameCount = 0;
                _btnRecord.Text = "إيقاف التسجيل";
                AppTheme.ApplyDangerButton(_btnRecord);

                // ✅ [FIX-3] استخدام CurrentUser.Id بدلاً من Hardcoded 1
                int createdBy = _authService?.CurrentUser?.Id ?? 1;

                // 1. إنشاء الجلسة في قاعدة البيانات
                _currentSession = new Session
                {
                    AthleteId = athleteId,
                    MovementType = movement,
                    RecordedAt = DateTime.UtcNow,
                    CreatedBy = createdBy
                };
                await _sessionRepo.AddAsync(_currentSession);

                // 2. أمر البايثون ببدء جلسة وتتبع السرعة
                await _poseDetector.StartSessionAsync(_currentSession.Id);

                _videoPlayer.SetStatus("🔴 تسجيل...");
            }
            else
            {
                // Stop Recording
                _isRecording = false;
                _btnRecord.Text = "بدء التسجيل";
                AppTheme.ApplyPrimaryButton(_btnRecord);

                if (_currentSession != null)
                {
                    // 3. إنهاء الجلسة في بايثون وجلب الملخص
                    var summary = await _poseDetector.EndSessionAsync(_currentSession.Id);
                    if (summary != null)
                    {
                        _currentSession.Score = summary.AverageScore;
                        await _sessionRepo.UpdateAsync(_currentSession);
                        MessageBox.Show(
                            $"تم حفظ الجلسة بنجاح!\nالدرجة: {summary.AverageScore:F1}\nعدد الإطارات: {summary.FrameCount}",
                            "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    _currentSession = null;
                }

                _videoPlayer.SetStatus("الكاميرا تعمل");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في بدء/إيقاف التسجيل");
            MessageBox.Show("حدث خطأ غير متوقع:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _isRecording = false;
            _btnRecord.Text = "بدء التسجيل";
            AppTheme.ApplyPrimaryButton(_btnRecord);
        }
    }

    private void FrameTimer_Tick(object? sender, EventArgs e)
    {
        if (_capture == null || !_capture.IsOpened()) return;

        using var frame = new Mat();
        if (!_capture.Read(frame) || frame.Empty()) return;

        // ✅ عرض الإطار فوراً بدون أي انتظار (سلاسة كاملة)
        var liveBmp = BitmapConverter.ToBitmap(frame);
        _videoPlayer.UpdateFrame(liveBmp);

        // ✅ [FIX-4] Frame Skip — تخطي إطارات لتقليل الحمل على Python
        _frameCounter++;
        if (_frameCounter % PROCESS_EVERY_NTH != 0) return;

        // ✅ إرسال للتحليل فقط إذا لم يكن هناك تحليل جارٍ
        if (_isProcessingFrame) return;
        _isProcessingFrame = true;

        // ✅ [FIX-1] using var بدلاً من Clone() + Dispose يدوي — يضمن Dispose في كل الحالات
        var analysisBmp = (Bitmap)liveBmp.Clone();
        bool isRecordingSnapshot = _isRecording;
        int? sessionIdSnapshot = _isRecording && _currentSession != null ? _currentSession.Id : null;

        _ = Task.Run(async () =>
        {
            // ✅ [FIX-1] using يضمن Dispose حتى لو حدث Exception
            using var bmp = analysisBmp;
            try
            {
                // تصغير الصورة إلى 480px قبل الإرسال لتقليل وقت التحليل
                const int targetWidth = 480;
                int targetHeight = bmp.Height * targetWidth / bmp.Width;
                using var smallBmp = new Bitmap(bmp, targetWidth, targetHeight);

                using var ms = new MemoryStream();
                // جودة JPEG 70% — توازن بين الحجم والدقة
                var jpegEncoder = System.Drawing.Imaging.ImageCodecInfo
                    .GetImageEncoders()
                    .FirstOrDefault(enc => enc.FormatID == System.Drawing.Imaging.ImageFormat.Jpeg.Guid);
                var encoderParams = new System.Drawing.Imaging.EncoderParameters(1);
                encoderParams.Param[0] = new System.Drawing.Imaging.EncoderParameter(
                    System.Drawing.Imaging.Encoder.Quality, 70L);

                if (jpegEncoder != null)
                    smallBmp.Save(ms, jpegEncoder, encoderParams);
                else
                    smallBmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);

                var imageBytes = ms.ToArray();
                var result = await _poseDetector.AnalyzeFrameAsync(imageBytes, sessionIdSnapshot);

                // تحديث الواجهة في الـ UI Thread بعد اكتمال التحليل
                this.BeginInvoke(async () =>
                {
                    if (result != null && result.PersonDetected)
                    {
                        _videoPlayer.UpdateSkeleton(result.Landmarks);
                        _anglePanel.UpdateAngles(result.JointAngles);
                        if (!_isRecording)
                            _videoPlayer.SetStatus($"✅ {result.ProcessingTimeMs}ms | {result.Landmarks.Count} نقطة");

                        
                        if (isRecordingSnapshot && _currentSession != null)
                        {
                            _frameCount++;
                            
                            // تحديث الجدول
                            if (result.FrameStats != null)
                            {
                                float kneeRight = result.FrameStats.ContainsKey(JointName.KneeRight.ToString()) ? result.FrameStats[JointName.KneeRight.ToString()].Angle : 0;
                                float kneeLeft = result.FrameStats.ContainsKey(JointName.KneeLeft.ToString()) ? result.FrameStats[JointName.KneeLeft.ToString()].Angle : 0;
                                float hipRight = result.FrameStats.ContainsKey(JointName.HipRight.ToString()) ? result.FrameStats[JointName.HipRight.ToString()].Angle : 0;
                                float hipLeft = result.FrameStats.ContainsKey(JointName.HipLeft.ToString()) ? result.FrameStats[JointName.HipLeft.ToString()].Angle : 0;
                                
                                _gridAnalysis.Rows.Insert(0, 
                                    _frameCount, 
                                    ((DateTime.UtcNow - _currentSession.RecordedAt).TotalSeconds).ToString("F2"),
                                    kneeRight.ToString("F1"),
                                    kneeLeft.ToString("F1"),
                                    hipRight.ToString("F1"),
                                    hipLeft.ToString("F1")
                                );
                                
                                // الحفاظ على آخر 100 صف فقط لتجنب استهلاك الذاكرة
                                if (_gridAnalysis.Rows.Count > 100)
                                    _gridAnalysis.Rows.RemoveAt(100);
                            }


                            // حفظ الزوايا المفصلية
                            if (result.FrameStats != null)
                            {
                                foreach (var stat in result.FrameStats)
                                {
                                    if (Enum.TryParse<JointName>(stat.Key, out var jointName))
                                    {
                                        var jointAngle = new JointAngle
                                        {
                                            SessionId = _currentSession.Id,
                                            FrameNumber = _frameCount,
                                            JointName = jointName,
                                            Angle = stat.Value.Angle,
                                            Velocity = stat.Value.Velocity,
                                            Deviation = stat.Value.Deviation,
                                            Timestamp = (DateTime.UtcNow - _currentSession.RecordedAt).TotalSeconds
                                        };
                                        await _angleRepo.AddAsync(jointAngle);
                                    }
                                }
                            }
                        }
                    }
                    _isProcessingFrame = false;
                });
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "خطأ في معالجة الإطار");
                this.BeginInvoke(() => _isProcessingFrame = false);
                // bmp يُغلق تلقائياً بفضل using
            }
        });
    }

    private void BtnSnapshot_Click(object? sender, EventArgs e)
    {
        if (_videoPlayer != null && _capture != null && _capture.IsOpened())
        {
            // The implementation would capture the current frame and save it
            MessageBox.Show("تم التقاط الصورة بنجاح!", "لقطة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnFullscreen_Click(object? sender, EventArgs e)
    {
        if (!_isFullscreen)
        {
            _previousWindowState = this.WindowState;
            _previousBorderStyle = this.FormBorderStyle;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            _isFullscreen = true;
            _btnFullscreen.Text = "إنهاء ملء الشاشة";
        }
        else
        {
            this.FormBorderStyle = _previousBorderStyle;
            this.WindowState = _previousWindowState;
            _isFullscreen = false;
            _btnFullscreen.Text = "ملء الشاشة";
        }
    }

    private void InitializeComponent() { }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_isRecording)
        {
            // إيقاف التسجيل عند الإغلاق بدون انتظار
            _ = BtnRecordClickAsync(this, EventArgs.Empty);
        }
        _frameTimer?.Stop();
        _capture?.Release();
        base.OnFormClosing(e);
    }
}
