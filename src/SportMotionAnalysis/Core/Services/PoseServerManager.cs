using System.Diagnostics;
using Serilog;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// يدير تشغيل وإيقاف Python FastAPI Server
/// </summary>
public class PoseServerManager : IDisposable
{
    private Process? _pythonProcess;
    private readonly string _pythonDir;
    private readonly string _pythonExe;
    private readonly string _mainScript;
    private bool _isDisposed;

    public PoseServerManager()
    {
        // تحديد مسار المجلد الذي يحتوي على python_server
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        // افتراض مسار الإنتاج أو التطوير
        var srcDir = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "..", "src", "python_server"));
        
        if (!Directory.Exists(srcDir))
        {
            // fallback (إذا كان مجلد مضغوط)
            srcDir = Path.Combine(baseDir, "python_server"); 
        }

        _pythonDir = srcDir;
        _mainScript = Path.Combine(_pythonDir, "main.py");
        
        // استخدام Virtual Environment إن وجد
        var venvPython = Path.Combine(_pythonDir, ".venv", "Scripts", "python.exe");
        _pythonExe = File.Exists(venvPython) ? venvPython : "python";
    }

    public void StartServer()
    {
        if (_pythonProcess != null && !_pythonProcess.HasExited)
        {
            Log.Information("Python Server is already running.");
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

            _pythonProcess = Process.Start(startInfo);
            
            if (_pythonProcess != null)
            {
                // التقاط السجلات في الخلفية
                _ = Task.Run(() => ReadStream(_pythonProcess.StandardOutput, false));
                _ = Task.Run(() => ReadStream(_pythonProcess.StandardError, true));
                
                Log.Information("Python Server started successfully with PID: {PID}", _pythonProcess.Id);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to start Python Server");
        }
    }

    public void StopServer()
    {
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
                    if (isError) Log.Warning("[Python Server] {Line}", line);
                    else Log.Debug("[Python Server] {Line}", line);
                }
            }
        }
        catch { /* تجاهل الأخطاء أثناء القراءة (خاصة عند الإغلاق) */ }
    }

    public void Dispose()
    {
        if (!_isDisposed)
        {
            StopServer();
            _isDisposed = true;
        }
    }
}
