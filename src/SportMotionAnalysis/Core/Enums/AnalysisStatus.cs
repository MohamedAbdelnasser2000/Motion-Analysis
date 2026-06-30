namespace SportMotionAnalysis.Core.Enums;

/// <summary>
/// حالة عملية التحليل
/// </summary>
public enum AnalysisStatus
{
    Idle       = 0,   // خامل
    Starting   = 1,   // يبدأ
    Running    = 2,   // يعمل
    Paused     = 3,   // متوقف مؤقتاً
    Stopping   = 4,   // يوقف
    Completed  = 5,   // اكتمل
    Error      = 6,   // خطأ
    NoServer   = 7    // Python Server غير متصل
}
