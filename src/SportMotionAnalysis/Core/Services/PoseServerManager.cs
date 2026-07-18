using System.Diagnostics;
using Microsoft.Extensions.Options;
using Serilog;
using SportMotionAnalysis.Core.Configuration;
using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// يدير تشغيل وإيقاف Python FastAPI Server مع مراقبة صحته وإعادة تشغيله تلقائياً.
/// </summary>
public class PoseServerManager : IDisposable
{
    private Process? _pythonProcess;
    private readonly string _pythonDir;
    private readonly string _pythonExe;
    private readonly string _mainScript;
    private readonly HttpClient _healthClient;
    private readonly string _healthUrl;
    private bool _isDisposed;
    private readonly AppRuntimeSettings _runtimeSettings;

    // ✅ Health Check تلقائي — يفحص كل 10 ثوانٍ ويعيد التشغيل عند الفشل
    private System.Timers.Timer? _healthTimer;
    private int _consecutiveFailures = 0;
    private readonly PythonServerConfig _config;
    /// <summary>حالة السيرفر — يُستخدم من MainForm لعرض مؤشر الحالة</summary>
    public bool IsRunning => _pythonProcess != null && !_pythonProcess.HasExited;

    /// <summary>حدث يُطلق عند إعادة التشغيل التلقائي</summary>
    public event EventHandler? ServerRestarted;

    public PoseServerManager(AppRuntimeSettings runtimeSettings, IOptions<PythonServerConfig> pythonOptions)
    {
        _runtimeSettings = runtimeSettings;
        _config = pythonOptions.Value;
        _healthClient = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };

        // تحديد مسار المجلد الذي يحتوي على python_server من الإعدادات المشتركة
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var configuredDir = runtimeSettings.PythonServerDirectory;
        if (string.IsNullOrWhiteSpace(configuredDir))
        {
            var dir = new DirectoryInfo(baseDir);
            while (dir != null)
            {
                var srcPythonServer = Path.Combine(dir.FullName, "src", "python_server");
                if (Directory.Exists(srcPythonServer))
                {
                    configuredDir = srcPythonServer;
                    break;
                }

                var pythonServer = Path.Combine(dir.FullName, "python_server");
                if (Directory.Exists(pythonServer))
                {
                    configuredDir = pythonServer;
                    break;
                }

                dir = dir.Parent;
            }

            if (string.IsNullOrWhiteSpace(configuredDir))
            {
                configuredDir = Path.Combine(baseDir, "python_server");
            }
        }

        _pythonDir = configuredDir;
        _mainScript = Path.Combine(_pythonDir, "main.py");
        _healthUrl = $"{runtimeSettings.AiServerUrl.TrimEnd('/')}/health";

        // استخدام Virtual Environment إن وجد
        var venvPython = Path.Combine(_pythonDir, ".venv", "Scripts", "python.exe");
        _pythonExe = File.Exists(venvPython) ? venvPython : "python";
    }

    public void StartServer()
    {
        if (_pythonProcess != null && !_pythonProcess.HasExited)
        {
            Log.Information("Python Server is already running (PID: {PID}).", _pythonProcess.Id);
            return;
        }

        if (!File.Exists(_mainScript))
        {
            Log.Error("Python script not found at {ScriptPath}", _mainScript);
            return;
        }

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = _pythonExe,
                Arguments = "main.py",
                WorkingDirectory = _pythonDir,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            // Set POSE_SERVER_PORT environment variable based on configured AiServerUrl
            if (Uri.TryCreate(_runtimeSettings.AiServerUrl, UriKind.Absolute, out var uri))
            {
                var port = uri.Port;
                if (port > 0)
                {
                    startInfo.Environment["POSE_SERVER_PORT"] = port.ToString();
                }
            }

            _pythonProcess = Process.Start(startInfo);

            if (_pythonProcess != null)
            {
                // التقاط السجلات في الخلفية
                _ = Task.Run(() => ReadStream(_pythonProcess.StandardOutput, isError: false));
                _ = Task.Run(() => ReadStream(_pythonProcess.StandardError, isError: true));

                Log.Information("Python Server started (PID: {PID}). Waiting for readiness...", _pythonProcess.Id);

                // ✅ بدء Health Check التلقائي بعد منح Python وقت للتهيئة
                _ = Task.Run(async () =>
                {
                    await Task.Delay(3000); // انتظار 3 ثوانٍ ليبدأ uvicorn
                    StartHealthMonitoring();
                });
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to start Python Server");
        }
    }

    /// <summary>
    /// ✅ يبدأ مراقبة صحة السيرفر كل 10 ثوانٍ ويعيد تشغيله إذا توقف.
    /// </summary>
    private void StartHealthMonitoring()
    {
        _healthTimer?.Dispose();
        _healthTimer = new System.Timers.Timer(_config.HealthCheckIntervalMs);
        _healthTimer.Elapsed += async (s, e) => await HealthCheckAsync();
        _healthTimer.AutoReset = true;
        _healthTimer.Start();
        Log.Information("Health monitoring started (every {Ms}ms).", _config.HealthCheckIntervalMs);
    }

    private async Task HealthCheckAsync()
    {
        if (_isDisposed) return;

        try
        {
            var response = await _healthClient.GetAsync(_healthUrl);
            if (response.IsSuccessStatusCode)
            {
                if (_consecutiveFailures > 0)
                    Log.Information("Python Server recovered after {Failures} failures.", _consecutiveFailures);
                _consecutiveFailures = 0;
            }
            else
            {
                await HandleHealthFailureAsync();
            }
        }
        catch
        {
            await HandleHealthFailureAsync();
        }
    }

    private async Task HandleHealthFailureAsync()
    {
        _consecutiveFailures++;
        Log.Warning("Python Server health check failed ({Count}/{Max}).", _consecutiveFailures, _config.MaxRetries);

        if (_consecutiveFailures >= _config.MaxRetries)
        {
            Log.Warning("Max failures reached. Restarting Python Server...");
            _consecutiveFailures = 0;
            StopServer();
            await Task.Delay(1000);
            StartServer();
            ServerRestarted?.Invoke(this, EventArgs.Empty);
        }
    }

    public void StopServer()
    {
        _healthTimer?.Stop();

        if (_pythonProcess != null && !_pythonProcess.HasExited)
        {
            try
            {
                Log.Information("Stopping Python Server...");
                _pythonProcess.Kill(entireProcessTree: true);
                _pythonProcess.WaitForExit(3000);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Error while stopping Python Server");
            }
            finally
            {
                _pythonProcess.Dispose();
                _pythonProcess = null;
            }
        }
    }

    private void ReadStream(StreamReader reader, bool isError)
    {
        try
        {
            while (!reader.EndOfStream && !_isDisposed)
            {
                var line = reader.ReadLine();
                if (!string.IsNullOrEmpty(line))
                {
                    if (isError) Log.Warning("[Python] {Line}", line);
                    else Log.Debug("[Python] {Line}", line);
                }
            }
        }
        catch { /* تجاهل الأخطاء أثناء الإغلاق */ }
    }

    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            _healthTimer?.Dispose();
            _healthClient.Dispose();
            StopServer();
        }
    }
}
