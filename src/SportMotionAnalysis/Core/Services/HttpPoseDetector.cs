using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Serilog;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using SportMotionAnalysis.Core.Interfaces;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// يتصل بـ Python FastAPI Server لتحليل الإطارات وإدارة الجلسات.
/// </summary>
public class HttpPoseDetector : IPoseDetector
{
    private readonly HttpClient _client;
    private bool _isConnected;
    private DateTime _lastHealthCheck = DateTime.MinValue;
    private static readonly TimeSpan _healthCheckThrottle = TimeSpan.FromSeconds(5);
    
    // إعدادات Serializer تجاهل حالة الأحرف وتحويل snake_case إلى PascalCase
    private readonly JsonSerializerOptions _jsonOpts = new() 
    { 
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    // Resize image if it exceeds a maximum dimension to reduce payload size
    private static byte[] ResizeIfNeeded(byte[] imageBytes)
    {
        const int maxDimension = 1024; // max width or height in pixels
        try
        {
            using var ms = new MemoryStream(imageBytes);
            using var original = Image.FromStream(ms);
            if (original.Width <= maxDimension && original.Height <= maxDimension)
                return imageBytes; // no resizing needed

            var ratio = Math.Min((float)maxDimension / original.Width, (float)maxDimension / original.Height);
            var newWidth = (int)(original.Width * ratio);
            var newHeight = (int)(original.Height * ratio);

            using var bitmap = new Bitmap(newWidth, newHeight);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            graphics.DrawImage(original, 0, 0, newWidth, newHeight);
            using var outMs = new MemoryStream();
            bitmap.Save(outMs, ImageFormat.Jpeg);
            return outMs.ToArray();
        }
        catch
        {
            // If any error occurs, fallback to original bytes
            return imageBytes;
        }
    }

    public bool IsConnected => _isConnected;

    public HttpPoseDetector(IHttpClientFactory httpClientFactory)
    {
        // استخدام العميل المسمى "PoseServer" المكوّن في Program.cs
        _client = httpClientFactory.CreateClient("PoseServer");
    }

    public async Task<bool> CheckHealthAsync(CancellationToken ct = default)
    {
        try
        {
            var response = await _client.GetAsync("/health", ct);
            _isConnected = response.IsSuccessStatusCode;
            return _isConnected;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "فشل الاتصال بـ Python Server");
            _isConnected = false;
            return false;
        }
    }

    public async Task<string> GetVersionAsync()
    {
        try
        {
            var response = await _client.GetStringAsync("/version");
            using var doc = JsonDocument.Parse(response);
            return doc.RootElement.GetProperty("mediapipe_version").GetString() ?? "Unknown";
        }
        catch
        {
            return "Unknown";
        }
    }

    public Task<bool> RestartServerAsync()
    {
        // سيتم إدارة التشغيل والإيقاف عبر PoseServerManager
        return Task.FromResult(true);
    }

    public async Task<PoseResult?> AnalyzeFrameAsync(byte[] frameBytes, int? sessionId = null, CancellationToken ct = default)
    {
            var now = DateTime.UtcNow;
            if ((now - _lastHealthCheck) > _healthCheckThrottle)
            {
                _lastHealthCheck = now;
                await CheckHealthAsync(ct);
            }
            // لا نعيد null إذا فشل الاتصال، نحاول إرسال الطلب على أي حال

        var sw = Stopwatch.StartNew();
        try
        {
            using var content = new MultipartFormDataContent();
            var resizedBytes = ResizeIfNeeded(frameBytes);
            var imageContent = new ByteArrayContent(resizedBytes);
            imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");
            content.Add(imageContent, "file", "frame.jpg");

            if (sessionId.HasValue)
            {
                content.Add(new StringContent(sessionId.Value.ToString()), "session_id");
            }

            var response = await _client.PostAsync("/analyze/frame", content, ct);
            if (!response.IsSuccessStatusCode)
            {
                return new PoseResult(false, new(), new(), 0, null, sw.ElapsedMilliseconds);
            }

            var json = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // استخراج النقاط المفصلية
            var landmarksList = new List<PoseLandmark>();
            if (root.TryGetProperty("landmarks", out var landmarksProp) && landmarksProp.ValueKind == JsonValueKind.Array)
            {
                int i = 0;
                foreach (var lm in landmarksProp.EnumerateArray())
                {
                    landmarksList.Add(new PoseLandmark(
                        Index: i++,
                        X: lm.GetProperty("x").GetSingle(),
                        Y: lm.GetProperty("y").GetSingle(),
                        Z: lm.GetProperty("z").GetSingle(),
                        Visibility: lm.GetProperty("visibility").GetSingle()
                    ));
                }
            }

            // استخراج الزوايا
            var anglesDict = new Dictionary<string, float>();
            if (root.TryGetProperty("angles", out var anglesProp))
            {
                foreach (var prop in anglesProp.EnumerateObject())
                {
                    anglesDict[prop.Name] = prop.Value.GetSingle();
                }
            }
            
            // استخراج الدرجة والإحصائيات
            float score = root.TryGetProperty("score", out var scoreProp) ? scoreProp.GetSingle() : 100f;
            
            Dictionary<string, JointFrameStat>? stats = null;
            if (root.TryGetProperty("frame_stats", out var statsProp) && statsProp.ValueKind == JsonValueKind.Object)
            {
                stats = new();
                foreach (var prop in statsProp.EnumerateObject())
                {
                    stats[prop.Name] = new JointFrameStat(
                        Angle: prop.Value.GetProperty("angle").GetSingle(),
                        Velocity: prop.Value.GetProperty("velocity").GetSingle(),
                        Deviation: prop.Value.GetProperty("deviation").GetSingle()
                    );
                }
            }

            Dictionary<string, float>? velocities = null;
            if (root.TryGetProperty("velocities", out var velProp) && velProp.ValueKind != JsonValueKind.Null)
                velocities = JsonSerializer.Deserialize<Dictionary<string, float>>(velProp.GetRawText(), _jsonOpts);

            Dictionary<string, float>? accelerations = null;
            if (root.TryGetProperty("accelerations", out var accProp) && accProp.ValueKind != JsonValueKind.Null)
                accelerations = JsonSerializer.Deserialize<Dictionary<string, float>>(accProp.GetRawText(), _jsonOpts);

            Dictionary<int, List<TrajectoryPointDto>>? trajectories = null;
            if (root.TryGetProperty("trajectories", out var trajProp) && trajProp.ValueKind != JsonValueKind.Null)
                trajectories = JsonSerializer.Deserialize<Dictionary<int, List<TrajectoryPointDto>>>(trajProp.GetRawText(), _jsonOpts);

            CenterOfMassDto? centerOfMass = null;
            if (root.TryGetProperty("center_of_mass", out var comProp) && comProp.ValueKind != JsonValueKind.Null)
                centerOfMass = JsonSerializer.Deserialize<CenterOfMassDto>(comProp.GetRawText(), _jsonOpts);

            List<PhaseDto>? phases = null;
            if (root.TryGetProperty("phases", out var phaseProp) && phaseProp.ValueKind != JsonValueKind.Null)
                phases = JsonSerializer.Deserialize<List<PhaseDto>>(phaseProp.GetRawText(), _jsonOpts);

            SymmetryDto? symmetry = null;
            if (root.TryGetProperty("symmetry", out var symProp) && symProp.ValueKind != JsonValueKind.Null)
                symmetry = JsonSerializer.Deserialize<SymmetryDto>(symProp.GetRawText(), _jsonOpts);

            return new PoseResult(
                PersonDetected: landmarksList.Count > 0,
                Landmarks: landmarksList,
                JointAngles: anglesDict,
                Score: score,
                FrameStats: stats,
                ProcessingTimeMs: sw.ElapsedMilliseconds,
                Velocities: velocities,
                Accelerations: accelerations,
                Trajectories: trajectories,
                CenterOfMass: centerOfMass,
                Phases: phases,
                Symmetry: symmetry
            );
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحليل الإطار عبر FastAPI");
            return null;
        }
    }

    public async Task<bool> StartSessionAsync(int sessionId, CancellationToken ct = default)
    {
        if (!_isConnected) return false;
        try
        {
            // إرسال طلب بدء الجلسة
            var payload = new { session_id = sessionId, reference_ranges = new Dictionary<string, object>() }; // يمكن تمرير المرجع لاحقاً
            var response = await _client.PostAsJsonAsync("/session/start", payload, ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to start session {SessionId}", sessionId);
            return false;
        }
    }

    public async Task<SessionSummary?> EndSessionAsync(int sessionId, CancellationToken ct = default)
    {
        if (!_isConnected) return null;
        try
        {
            var response = await _client.PostAsync($"/session/end/{sessionId}", null, ct);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync(ct);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                return new SessionSummary(
                    SessionId: root.GetProperty("session_id").GetInt32(),
                    DurationSeconds: root.GetProperty("duration_seconds").GetSingle(),
                    FrameCount: root.GetProperty("frame_count").GetInt32(),
                    AverageFps: root.GetProperty("average_fps").GetSingle(),
                    AverageScore: root.GetProperty("average_score").GetSingle()
                );
            }
            return null;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to end session {SessionId}", sessionId);
            return null;
        }
    }

    public void Dispose()
    {
        // _client مُدار بواسطة IHttpClientFactory
    }
}
