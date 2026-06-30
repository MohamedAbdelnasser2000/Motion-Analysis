using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Serilog;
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
    
    // إعدادات Serializer تجاهل حالة الأحرف
    private readonly JsonSerializerOptions _jsonOpts = new() { PropertyNameCaseInsensitive = true };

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
        // إذا لم يكن متصلاً، حاول الاتصال مرة واحدة كل 5 ثوان فحسب (Throttle)
        if (!_isConnected)
        {
            var now = DateTime.UtcNow;
            if ((now - _lastHealthCheck) > _healthCheckThrottle)
            {
                _lastHealthCheck = now;
                await CheckHealthAsync(ct);
            }
            if (!_isConnected) return null;
        }

        var sw = Stopwatch.StartNew();
        try
        {
            using var content = new MultipartFormDataContent();
            var imageContent = new ByteArrayContent(frameBytes);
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

            return new PoseResult(
                PersonDetected: landmarksList.Count > 0,
                Landmarks: landmarksList,
                JointAngles: anglesDict,
                Score: score,
                FrameStats: stats,
                ProcessingTimeMs: sw.ElapsedMilliseconds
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
