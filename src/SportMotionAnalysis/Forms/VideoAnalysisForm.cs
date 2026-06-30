using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.ComponentModel;
using System.IO;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.UI.Controls;
using SportMotionAnalysis.UI.Themes;

namespace SportMotionAnalysis.Forms;

[DesignerCategory("Code")]
public partial class VideoAnalysisForm : Form
{
    private readonly IPoseDetector _poseDetector;
    private VideoCapture? _capture;
    private System.Windows.Forms.Timer _playbackTimer;
    private bool _isPlaying = false;
    private bool _isProcessingFrame = false;
    
    private VideoPlayerControl _videoPlayer;
    private SkeletonRendererControl _skeletonRenderer;
    private AnglePanelControl _anglePanel;
    private TimelineControl _timeline;
    private Button _btnOpen;
    private Button _btnPlayPause;
    
    public VideoAnalysisForm()
    {
        InitializeComponent();
    }

    public VideoAnalysisForm(IPoseDetector poseDetector)
    {
        _poseDetector = poseDetector;
        InitializeComponent();
        SetupUI();
        
        _playbackTimer = new System.Windows.Forms.Timer { Interval = 33 };
        _playbackTimer.Tick += PlaybackTimer_Tick;
    }

    private void SetupUI()
    {
        this.Text = "تحليل مقاطع الفيديو المسجلة";
        this.Size = new System.Drawing.Size(1200, 800);
        this.BackColor = AppTheme.Background;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        
        var pnlVideo = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
        _videoPlayer = new VideoPlayerControl { Dock = DockStyle.Fill };
        _skeletonRenderer = new SkeletonRendererControl { Dock = DockStyle.Fill };
        _videoPlayer.Controls.Add(_skeletonRenderer);
        
        var pnlTimeline = new Panel { Dock = DockStyle.Bottom, Height = 100, Padding = new Padding(10) };
        _timeline = new TimelineControl { Dock = DockStyle.Top };
        _timeline.FrameSeek += (s, frameIdx) => SeekFrame(frameIdx);
        
        _btnOpen = new Button { Text = "فتح فيديو", Width = 120, Height = 40, Location = new System.Drawing.Point(10, 50) };
        AppTheme.ApplySecondaryButton(_btnOpen);
        _btnOpen.Click += BtnOpen_Click;
        
        _btnPlayPause = new Button { Text = "تشغيل", Width = 120, Height = 40, Location = new System.Drawing.Point(140, 50), Enabled = false };
        AppTheme.ApplySuccessButton(_btnPlayPause);
        _btnPlayPause.Click += BtnPlayPause_Click;
        
        pnlTimeline.Controls.Add(_timeline);
        pnlTimeline.Controls.Add(_btnOpen);
        pnlTimeline.Controls.Add(_btnPlayPause);
        
        pnlVideo.Controls.Add(_videoPlayer);
        pnlVideo.Controls.Add(pnlTimeline);
        
        var pnlRight = new Panel { Dock = DockStyle.Right, Width = 350, Padding = new Padding(20) };
        _anglePanel = new AnglePanelControl { Dock = DockStyle.Fill };
        pnlRight.Controls.Add(_anglePanel);
        
        this.Controls.Add(pnlVideo);
        this.Controls.Add(pnlRight);
    }

    private void BtnOpen_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog { Filter = "Video Files|*.mp4;*.avi;*.mov" };
        if (ofd.ShowDialog() == DialogResult.OK)
        {
            LoadVideo(ofd.FileName);
        }
    }

    private void LoadVideo(string path)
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
        _btnPlayPause.Enabled = true;
        _btnPlayPause.Text = "تشغيل";
        _isPlaying = false;
        
        double fps = _capture.Get(VideoCaptureProperties.Fps);
        if (fps > 0) _playbackTimer.Interval = (int)(1000 / fps);

        SeekFrame(0);
    }

    private void BtnPlayPause_Click(object sender, EventArgs e)
    {
        _isPlaying = !_isPlaying;
        if (_isPlaying)
        {
            _btnPlayPause.Text = "إيقاف مؤقت";
            _playbackTimer.Start();
        }
        else
        {
            _btnPlayPause.Text = "تشغيل";
            _playbackTimer.Stop();
        }
    }

    private void SeekFrame(int frameIndex)
    {
        if (_capture == null || !_capture.IsOpened()) return;
        _capture.Set(VideoCaptureProperties.PosFrames, frameIndex);
        ProcessNextFrame();
    }

    private async void PlaybackTimer_Tick(object sender, EventArgs e)
    {
        if (!_isPlaying || _capture == null) return;
        
        int currentPos = (int)_capture.Get(VideoCaptureProperties.PosFrames);
        if (currentPos >= _timeline.TotalFrames - 1)
        {
            _isPlaying = false;
            _btnPlayPause.Text = "تشغيل";
            _playbackTimer.Stop();
            return;
        }

        if (!_isProcessingFrame)
        {
            _timeline.CurrentFrame = currentPos + 1;
            ProcessNextFrame();
        }
    }

    private async void ProcessNextFrame()
    {
        if (_capture == null || !_capture.IsOpened() || _isProcessingFrame) return;

        using var frame = new Mat();
        if (_capture.Read(frame) && !frame.Empty())
        {
            var bmp = BitmapConverter.ToBitmap(frame);
            _videoPlayer.UpdateFrame(bmp);

            _isProcessingFrame = true;
            try
            {
                using var ms = new MemoryStream();
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                var imageBytes = ms.ToArray();

                var result = await _poseDetector.AnalyzeFrameAsync(imageBytes);
                if (result != null)
                {
                    _skeletonRenderer.UpdateSkeleton(result.Landmarks);
                    _anglePanel.UpdateAngles(result.JointAngles);
                }
            }
            catch {}
            finally { _isProcessingFrame = false; }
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
