using OpenCvSharp;
using OpenCvSharp.Extensions;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Data.Repositories;
using SportMotionAnalysis.UI.Controls;
using SportMotionAnalysis.UI.Themes;
using System.ComponentModel;
using System.Text.Json;

namespace SportMotionAnalysis.Forms;

[DesignerCategory("Code")]
public partial class AnalysisForm : Form
{
    private readonly IPoseDetector _poseDetector;
    private readonly AthleteRepository _athleteRepo;
    private readonly SessionRepository _sessionRepo;
    private readonly JointAngleRepository _angleRepo;

    private VideoCapture? _capture;
    private System.Windows.Forms.Timer _frameTimer;
    private bool _isProcessingFrame = false;
    
    // تسجيل الجلسة
    private bool _isRecording = false;
    private Session? _currentSession;
    private int _frameCount = 0;
    
    // UI Controls
    private VideoPlayerControl _videoPlayer = null!;
    private AnglePanelControl _anglePanel = null!;
    private Button _btnCamera = null!;
    private Button _btnRecord = null!;
    private ComboBox _cmbAthletes = null!;
    private ComboBox _cmbMovement = null!;
    
    public AnalysisForm()
    {
        InitializeComponent();
    }

    public AnalysisForm(
        IPoseDetector poseDetector,
        AthleteRepository athleteRepo,
        SessionRepository sessionRepo,
        JointAngleRepository angleRepo)
    {
        _poseDetector = poseDetector;
        _athleteRepo = athleteRepo;
        _sessionRepo = sessionRepo;
        _angleRepo = angleRepo;
        
        InitializeComponent();
        SetupUI();
        LoadDataAsync();
        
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
        
        // Video Panel
        var pnlVideo = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
        _videoPlayer = new VideoPlayerControl { Dock = DockStyle.Fill };
        pnlVideo.Controls.Add(_videoPlayer);
        
        // Right Panel
        var pnlRight = new Panel { Dock = DockStyle.Right, Width = 350, Padding = new Padding(20) };
        
        // Controls Panel (Top of Right Panel)
        var pnlControls = new Panel { Dock = DockStyle.Top, Height = 180 };
        
        var lblAthlete = new Label { Text = "الرياضي:", Dock = DockStyle.Top, Height = 30, ForeColor = AppTheme.TextPrimary, Font = AppTheme.FontRegular(11) };
        _cmbAthletes = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Name", ValueMember = "Id", Font = AppTheme.FontRegular(11) };
        
        var lblMovement = new Label { Text = "الحركة:", Dock = DockStyle.Top, Height = 30, ForeColor = AppTheme.TextPrimary, Font = AppTheme.FontRegular(11) };
        _cmbMovement = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontRegular(11) };
        _cmbMovement.DataSource = Enum.GetValues(typeof(MovementType));
        
        _btnCamera = new Button { Dock = DockStyle.Top, Height = 40, Text = "تشغيل الكاميرا", Margin = new Padding(0, 10, 0, 0) };
        AppTheme.ApplySecondaryButton(_btnCamera);
        _btnCamera.Click += BtnCamera_Click;
        
        _btnRecord = new Button { Dock = DockStyle.Top, Height = 40, Text = "بدء التسجيل", Enabled = false };
        AppTheme.ApplyPrimaryButton(_btnRecord);
        _btnRecord.Click += BtnRecord_Click;
        
        pnlControls.Controls.Add(_btnRecord);
        pnlControls.Controls.Add(_btnCamera);
        pnlControls.Controls.Add(_cmbMovement);
        pnlControls.Controls.Add(lblMovement);
        pnlControls.Controls.Add(_cmbAthletes);
        pnlControls.Controls.Add(lblAthlete);
        
        // Angles Panel
        _anglePanel = new AnglePanelControl { Dock = DockStyle.Fill };
        
        pnlRight.Controls.Add(_anglePanel);
        pnlRight.Controls.Add(pnlControls);
        
        this.Controls.Add(pnlVideo);
        this.Controls.Add(pnlRight);
    }

    private async void LoadDataAsync()
    {
        var athletes = await _athleteRepo.GetAllAsync();
        _cmbAthletes.DataSource = null;
        _cmbAthletes.DisplayMember = "Name";
        _cmbAthletes.ValueMember = "Id";
        _cmbAthletes.DataSource = athletes.ToList();
    }
    
    private async void BtnCamera_Click(object sender, EventArgs e)
    {
        if (_capture == null || !_capture.IsOpened())
        {
            _btnCamera.Enabled = false;
            _btnCamera.Text = "جاري الاتصال بالكاميرا...";
            
            // فتح الكاميرا في مسار خلفي لمنع تجميد الواجهة
            _capture = await Task.Run(() => new VideoCapture(0, VideoCaptureAPIs.DSHOW));
            
            if (!_capture.IsOpened())
            {
                MessageBox.Show("لا يمكن الوصول للكاميرا");
                _btnCamera.Enabled = true;
                _btnCamera.Text = "تشغيل الكاميرا";
                return;
            }
            
            // *** الإصلاح الأساسي: التحقق من اتصال Python Server ***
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
                BtnRecord_Click(sender, e); // Stop recording first
            }
            
            _frameTimer.Stop();
            _capture.Release();
            _capture = null;
            _videoPlayer.SetStatus("الكاميرا مغلقة");
            _videoPlayer.UpdateFrame(null);
            _btnCamera.Text = "تشغيل الكاميرا";
            AppTheme.ApplySecondaryButton(_btnCamera);
            _btnRecord.Enabled = false;
        }
    }
    
    private async void BtnRecord_Click(object sender, EventArgs e)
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
                
                // 1. إنشاء الجلسة في قاعدة البيانات
                _currentSession = new Session
                {
                    AthleteId = athleteId,
                    MovementType = movement,
                    RecordedAt = DateTime.UtcNow,
                    CreatedBy = 1 // يجب تغييره لمعرف المستخدم المسجل لاحقاً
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
                        MessageBox.Show($"تم حفظ الجلسة بنجاح!\nالدرجة: {summary.AverageScore:F1}\nعدد الإطارات: {summary.FrameCount}");
                    }
                    _currentSession = null;
                }
                
                _videoPlayer.SetStatus("الكاميرا تعمل");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ غير متوقع:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _isRecording = false;
            _btnRecord.Text = "بدء التسجيل";
            AppTheme.ApplyPrimaryButton(_btnRecord);
        }
    }
    
    private void FrameTimer_Tick(object sender, EventArgs e)
    {
        if (_capture == null || !_capture.IsOpened()) return;

        using var frame = new Mat();
        if (!_capture.Read(frame) || frame.Empty()) return;

        // ✅ عرض الإطار فوراً بدون أي انتظار (سلاسة كاملة)
        var liveBmp = BitmapConverter.ToBitmap(frame);
        _videoPlayer.UpdateFrame(liveBmp);

        // ✅ إرسال للتحليل فقط إذا لم يكن هناك تحليل جارٍ (لا يُعطّل الفيديو)
        if (_isProcessingFrame) return;
        _isProcessingFrame = true;

        // نسخة منفصلة للتحليل في الخلفية
        var analysisBmp = (Bitmap)liveBmp.Clone();
        bool isRecordingSnapshot = _isRecording;
        int? sessionIdSnapshot = _isRecording && _currentSession != null ? _currentSession.Id : null;

        _ = Task.Run(async () =>
        {
            try
            {
                // *** تصغير الصورة إلى 480px قبل الإرسال لتقليل وقت التحليل ***
                const int targetWidth = 480;
                int targetHeight = analysisBmp.Height * targetWidth / analysisBmp.Width;
                using var smallBmp = new Bitmap(analysisBmp, targetWidth, targetHeight);
                analysisBmp.Dispose();

                using var ms = new MemoryStream();
                // جودة JPEG 70% — توازن بين الحجم والدقة
                var jpegEncoder = System.Drawing.Imaging.ImageCodecInfo
                    .GetImageEncoders()
                    .FirstOrDefault(e => e.FormatID == System.Drawing.Imaging.ImageFormat.Jpeg.Guid);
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
            catch
            {
                this.BeginInvoke(() => _isProcessingFrame = false);
                analysisBmp?.Dispose();
            }
        });

    }


    private void InitializeComponent() {}


    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_isRecording)
        {
            BtnRecord_Click(this, EventArgs.Empty);
        }
        _frameTimer?.Stop();
        _capture?.Release();
        base.OnFormClosing(e);
    }
}
