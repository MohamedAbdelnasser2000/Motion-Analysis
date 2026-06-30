namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// إعدادات التطبيق (Key-Value Store)
/// </summary>
public class AppSetting
{
    /// <summary>مفتاح الإعداد (Primary Key)</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>قيمة الإعداد</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>وصف الإعداد</summary>
    public string? Description { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // ============== Default Settings Keys ==============
    public static class Keys
    {
        public const string Language         = "Language";           // ar / en
        public const string CameraIndex      = "CameraIndex";        // 0, 1, 2
        public const string CameraResolution = "CameraResolution";   // 640x480
        public const string AiServerUrl      = "AiServerUrl";        // http://localhost:5000
        public const string ModelComplexity  = "ModelComplexity";    // 0 / 1 / 2
        public const string FrameSkip        = "FrameSkip";          // 1 = no skip
        public const string AlertSound       = "AlertSound";         // true/false
        public const string AlertThreshold   = "AlertThreshold";     // 15 (degrees)
        public const string DatabasePath     = "DatabasePath";       // path to .db
        public const string ReportsPath      = "ReportsPath";        // path to reports folder
        public const string AutoBackup       = "AutoBackup";         // true/false
        public const string BackupInterval   = "BackupInterval";     // days
        public const string Theme            = "Theme";              // light / dark
        public const string LastCalibration  = "LastCalibration";    // calibration id
        public const string FirstRun         = "FirstRun";           // true/false
    }
}
