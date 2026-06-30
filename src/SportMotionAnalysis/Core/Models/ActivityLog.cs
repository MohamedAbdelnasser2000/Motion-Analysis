namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// سجل نشاطات المستخدمين — لتتبع كل العمليات
/// </summary>
public class ActivityLog
{
    public int Id { get; set; }

    /// <summary>المستخدم الذي نفذ الإجراء</summary>
    public int UserId { get; set; }

    /// <summary>نوع الإجراء (Login, StartSession, SaveReport, ...)</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>تفاصيل إضافية (JSON أو نص)</summary>
    public string? Details { get; set; }

    /// <summary>هل نجح الإجراء؟</summary>
    public bool IsSuccess { get; set; } = true;

    /// <summary>رسالة الخطأ (إن وجد)</summary>
    public string? ErrorMessage { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual User User { get; set; } = null!;

    // ============== Action Constants ==============
    public static class Actions
    {
        public const string Login          = "Login";
        public const string Logout         = "Logout";
        public const string StartSession   = "StartSession";
        public const string StopSession    = "StopSession";
        public const string SaveSession    = "SaveSession";
        public const string GenerateReport = "GenerateReport";
        public const string ExportData     = "ExportData";
        public const string AddAthlete     = "AddAthlete";
        public const string EditAthlete    = "EditAthlete";
        public const string DeleteAthlete  = "DeleteAthlete";
        public const string Calibrate      = "Calibrate";
        public const string ChangeSettings = "ChangeSettings";
        public const string Backup         = "Backup";
        public const string Restore        = "Restore";
    }
}
