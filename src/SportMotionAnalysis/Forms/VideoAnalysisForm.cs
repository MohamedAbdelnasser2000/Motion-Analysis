using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.ComponentModel;
using System.IO;
using Microsoft.Extensions.Options;
using Serilog;
using SportMotionAnalysis.Core.Configuration;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.UI.Controls;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.Forms;


public partial class VideoAnalysisForm : Form
{
    private readonly IPoseDetector? _poseDetector;
    private readonly AnalysisConfig _analysisCfg;
    private VideoCapture? _capture;
    private System.Windows.Forms.Timer? _playbackTimer;
    private bool _isPlaying = false;
    private bool _isProcessingFrame = false;
    
    private double _baseFps = 30;
    private double _currentSpeed = 1.0;
    
    // UI Controls
    private VideoPlayerControl? _videoPlayer;
    private AnglePanelControl? _anglePanel;
    private AdvancedTimelineControl? _timeline;
    
    private Button? _btnOpen;
    private Button? _btnPlayPause;
    private Button? _btnPrevFrame;
    private Button? _btnNextFrame;
    private ComboBox? _cmbSpeed;
    private Label? _lblStatus;
    
    public VideoAnalysisForm()
    {
        InitializeComponent();
    }

    public VideoAnalysisForm(IPoseDetector poseDetector, IOptions<AnalysisConfig> analysisOptions)
    {
        _poseDetector = poseDetector;
        _analysisCfg = analysisOptions.Value;
        InitializeComponent();
        SetupUI();
        
        _playbackTimer = new System.Windows.Forms.Timer { Interval = 33 };
        _playbackTimer.Tick += PlaybackTimer_Tick;
    }

    private void SetupUI()
    {
        this.Text = "Video Analysis — KINEMATIX PRO";
        this.Size = new System.Drawing.Size(1200, 800);
        this.BackColor = AppTheme.Background;
        this.RightToLeft = RightToLeft.No; // Enforce LTR for consistent UI

        var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
        
        var pnlVideoWrapper = new GlassCardPanel { Dock = DockStyle.Fill, Padding = new Padding(4) };
        _videoPlayer = new VideoPlayerControl { Dock = DockStyle.Fill };
        pnlVideoWrapper.Controls.Add(_videoPlayer);
        
        var pnlControls = new GlassCardPanel { Dock = DockStyle.Bottom, Height = 130, Margin = new Padding(0, 16, 0, 0) };
        
        _timeline = new AdvancedTimelineControl { Dock = DockStyle.Top, Height = 60 };
        _timeline.FrameChanged += (s, frameIdx) => SeekFrame(frameIdx);
        
        var pnlButtons = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(0, 10, 0, 0) };
        
        _btnOpen = new Button { Text = "Open Video", Width = 120, Height = 40, Dock = DockStyle.Left, FlatStyle = FlatStyle.Flat, BackColor = AppTheme.PrimaryContainer, ForeColor = AppTheme.OnPrimary, Font = AppTheme.FontBold() };
        _btnOpen.FlatAppearance.BorderSize = 0;
        _btnOpen.Click += BtnOpen_Click;
        
        _btnPlayPause = new Button { Text = "Play", Width = 100, Height = 40, Dock = DockStyle.Left, Enabled = false, Margin = new Padding(10, 0, 0, 0), FlatStyle = FlatStyle.Flat, BackColor = AppTheme.Secondary, ForeColor = AppTheme.OnSecondary, Font = AppTheme.FontBold() };
        _btnPlayPause.FlatAppearance.BorderSize = 0;
        _btnPlayPause.Click += BtnPlayPause_Click;

        _btnPrevFrame = new Button { Text = "< Step", Width = 80, Height = 40, Dock = DockStyle.Left, Enabled = false, Margin = new Padding(5, 0, 0, 0), FlatStyle = FlatStyle.Flat, BackColor = AppTheme.SurfaceContainerHighest, ForeColor = AppTheme.OnSurface };
        _btnPrevFrame.FlatAppearance.BorderSize = 0;
        _btnPrevFrame.Click += (s, e) => StepFrame(-1);

        _btnNextFrame = new Button { Text = "Step >", Width = 80, Height = 40, Dock = DockStyle.Left, Enabled = false, Margin = new Padding(5, 0, 0, 0), FlatStyle = FlatStyle.Flat, BackColor = AppTheme.SurfaceContainerHighest, ForeColor = AppTheme.OnSurface };
        _btnNextFrame.FlatAppearance.BorderSize = 0;
        _btnNextFrame.Click += (s, e) => StepFrame(1);

        _lblStatus = new Label { Text = "Ready", AutoSize = true, Dock = DockStyle.Right, TextAlign = System.Drawing.ContentAlignment.MiddleRight, ForeColor = AppTheme.OnSurfaceVariant, Padding = new Padding(0, 10, 0, 0) };

        var lblSpeed = new Label { Text = "Speed:", Width = 50, Height = 40, Dock = DockStyle.Right, TextAlign = System.Drawing.ContentAlignment.MiddleCenter, ForeColor = AppTheme.OnSurface };
        _cmbSpeed = new ComboBox { Width = 80, DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Right, Margin = new Padding(0, 8, 20, 0) };
        _cmbSpeed.Items.AddRange(new object[] { "0.25x", "0.5x", "1.0x", "1.5x", "2.0x" });
        _cmbSpeed.SelectedIndex = 2; // Default 1.0x
        _cmbSpeed.SelectedIndexChanged += CmbSpeed_SelectedIndexChanged;

        pnlButtons.Controls.Add(_cmbSpeed);
        pnlButtons.Controls.Add(lblSpeed);
        pnlButtons.Controls.Add(_lblStatus);
        
        pnlButtons.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 10 });
        pnlButtons.Controls.Add(_btnNextFrame);
        pnlButtons.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 5 });
        pnlButtons.Controls.Add(_btnPrevFrame);
        pnlButtons.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 10 });
        pnlButtons.Controls.Add(_btnPlayPause);
        pnlButtons.Controls.Add(_btnOpen);
        
        pnlControls.Controls.Add(pnlButtons);
        pnlControls.Controls.Add(_timeline);
        
        pnlMain.Controls.Add(pnlVideoWrapper);
        pnlMain.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 16 });
        pnlMain.Controls.Add(pnlControls);
        
        // Right Panel (Angles)
        var pnlRight = new GlassCardPanel { Dock = DockStyle.Right, Width = 350, Margin = new Padding(16) };
        _anglePanel = new AnglePanelControl { Dock = DockStyle.Fill };
        
        var lblAngles = new Label { Text = "JOINT ANGLES", Dock = DockStyle.Top, Height = 30, ForeColor = AppTheme.Primary, Font = AppTheme.FontLabel() };
        pnlRight.Controls.Add(_anglePanel);
        pnlRight.Controls.Add(lblAngles);
        
        this.Controls.Add(pnlMain);
        this.Controls.Add(pnlRight);
    }

    private void BtnOpen_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog { Filter = "Video Files|*.mp4;*.avi;*.mov" };
        if (ofd.ShowDialog() == DialogResult.OK)
        {
            LoadVideo(ofd.FileName);
        }
    }

    private void LoadVideo(string path)
    {
        try
        {
            _capture?.Release();
            _capture = new VideoCapture(path);
            
            if (!_capture.IsOpened())
            {
                MessageBox.Show("فشل في فتح الفيديو");
                return;
            }

            _timeline.TotalFrames = (int)_capture.Get(VideoCaptureProperties.FrameCount);
            _timeline.CurrentFrame = 0;
            
            _baseFps = _capture.Get(VideoCaptureProperties.Fps);
            if (_baseFps <= 0) _baseFps = 30; // Fallback
            
            UpdateTimerInterval();

            _btnPlayPause.Enabled = true;
            _btnPrevFrame.Enabled = true;
            _btnNextFrame.Enabled = true;
            _btnPlayPause.Text = "تشغيل";
            _isPlaying = false;
            
            _lblStatus.Text = $"تم فتح الفيديو: {_timeline.TotalFrames} إطارات, {_baseFps:F1} FPS";

            SeekFrame(0);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to load video");
            MessageBox.Show("حدث خطأ أثناء تحميل الفيديو.");
        }
    }

    private void CmbSpeed_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cmbSpeed.SelectedItem is string speedStr)
        {
            string val = speedStr.Replace("x", "");
            if (double.TryParse(val, out double speed))
            {
                _currentSpeed = speed;
                UpdateTimerInterval();
            }
        }
    }

    private void UpdateTimerInterval()
    {
        if (_baseFps > 0 && _currentSpeed > 0)
        {
            // Interval (ms) = 1000 / (FPS * Speed)
            int interval = (int)(1000 / (_baseFps * _currentSpeed));
            _playbackTimer.Interval = Math.Max(1, interval);
        }
    }

    private void BtnPlayPause_Click(object? sender, EventArgs e)
    {
        _isPlaying = !_isPlaying;
        if (_isPlaying)
        {
            if (_timeline.CurrentFrame >= _timeline.TotalFrames - 1)
                SeekFrame(0); // Restart if at end

            _btnPlayPause.Text = "إيقاف مؤقت";
            AppTheme.ApplyDangerButton(_btnPlayPause);
            _playbackTimer.Start();
        }
        else
        {
            _btnPlayPause.Text = "تشغيل";
            AppTheme.ApplySuccessButton(_btnPlayPause);
            _playbackTimer.Stop();
        }
    }

    private void StepFrame(int step)
    {
        if (_capture == null || !_capture.IsOpened()) return;
        
        // إيقاف التشغيل عند التنقل اليدوي
        if (_isPlaying) BtnPlayPause_Click(this, EventArgs.Empty);
        
        int nextFrame = _timeline.CurrentFrame + step;
        if (nextFrame >= 0 && nextFrame < _timeline.TotalFrames)
        {
            SeekFrame(nextFrame);
        }
    }

    private void SeekFrame(int frameIndex)
    {
        if (_capture == null || !_capture.IsOpened()) return;
        _capture.Set(VideoCaptureProperties.PosFrames, frameIndex);
        _timeline.CurrentFrame = frameIndex;
        _ = ProcessNextFrameAsync();
    }

    private void PlaybackTimer_Tick(object? sender, EventArgs e)
    {
        if (!_isPlaying || _capture == null) return;
        
        int currentPos = (int)_capture.Get(VideoCaptureProperties.PosFrames);
        if (currentPos >= _timeline.TotalFrames - 1)
        {
            // نهاية الفيديو
            _isPlaying = false;
            _btnPlayPause.Text = "تشغيل";
            AppTheme.ApplySuccessButton(_btnPlayPause);
            _playbackTimer.Stop();
            return;
        }

        if (!_isProcessingFrame)
        {
            _timeline.CurrentFrame = currentPos + 1;
            _ = ProcessNextFrameAsync();
        }
    }

    private async Task ProcessNextFrameAsync()
    {
        if (_capture == null || !_capture.IsOpened() || _isProcessingFrame) return;

        using var frame = new Mat();
        if (_capture.Read(frame) && !frame.Empty())
        {
            var liveBmp = BitmapConverter.ToBitmap(frame);
            _videoPlayer.UpdateFrame(liveBmp); // عرض الإطار فوراً

            _isProcessingFrame = true;
            
            // نسخة منفصلة للتحليل
            var analysisBmp = (Bitmap)liveBmp.Clone();

            try
            {
                var result = await Task.Run(async () => 
                {
                    using var bmp = analysisBmp;
                    using var ms = new MemoryStream();
                    
                    // تصغير سريع للتحليل
                    int targetWidth = _analysisCfg.ResizeWidth;
                    int targetHeight = bmp.Height * targetWidth / bmp.Width;
                    using var smallBmp = new Bitmap(bmp, targetWidth, targetHeight);
                    
                    smallBmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    return await _poseDetector.AnalyzeFrameAsync(ms.ToArray());
                });

                if (result != null && result.PersonDetected)
                {
                    _videoPlayer.UpdateSkeleton(result.Landmarks);
                    _anglePanel.UpdateAngles(result.JointAngles);
                }
                else
                {
                    // مسح الهيكل إذا لم يتم اكتشاف شخص
                    _videoPlayer.UpdateSkeleton(new List<SportMotionAnalysis.Core.Interfaces.PoseLandmark>());
                }
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Frame analysis failed during video playback");
                analysisBmp?.Dispose();
            }
            finally 
            { 
                _isProcessingFrame = false; 
            }
        }
    }

    private void InitializeComponent() {}

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _playbackTimer?.Stop();
        _capture?.Release();
        base.OnFormClosing(e);
    }
}
