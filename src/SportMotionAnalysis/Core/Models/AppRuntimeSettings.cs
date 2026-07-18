namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// إعدادات تشغيل مشتركة تُضبط عند البدء وتُستخدم عبر الخدمات أثناء runtime.
/// </summary>
public class AppRuntimeSettings
{
    public string AiServerUrl { get; set; } = "http://127.0.0.1:8000";
    public string PythonServerDirectory { get; set; } = string.Empty;
}
