namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// إطار واحد من البوز (33 نقطة مخزنة كـ JSON)
/// يُحفظ كل 5 إطارات فقط لتوفير المساحة
/// </summary>
public class PoseFrame
{
    public int Id { get; set; }

    public int SessionId { get; set; }

    /// <summary>رقم الإطار في الفيديو (0-based)</summary>
    public int FrameNumber { get; set; }

    /// <summary>الطابع الزمني بالثواني من بداية الجلسة</summary>
    public double Timestamp { get; set; }

    /// <summary>
    /// بيانات 33 نقطة كـ JSON
    /// Format: [{"x":0.5,"y":0.3,"z":0.1,"visibility":0.99}, ...]
    /// </summary>
    public string LandmarksJson { get; set; } = "[]";

    /// <summary>هل تم اكتشاف الشخص في هذا الإطار؟</summary>
    public bool PersonDetected { get; set; } = false;

    // Navigation
    public virtual Session Session { get; set; } = null!;
}
