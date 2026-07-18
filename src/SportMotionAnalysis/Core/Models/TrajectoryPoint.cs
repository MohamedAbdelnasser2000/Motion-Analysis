using System;

namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// نقطة مسار لـ Landmark واحد في Frame واحد
/// </summary>
public class TrajectoryPoint
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    
    /// <summary>رقم الـ Landmark (0-32 في MediaPipe)</summary>
    public int LandmarkId { get; set; }
    
    /// <summary>الاحداثيات المكانية (Normalized 0-1)</summary>
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
    
    /// <summary>الزمن بالثواني من بداية الجلسة</summary>
    public float Timestamp { get; set; }
    
    /// <summary>سرعة النقطة (وحدة/ثانية)</summary>
    public float Velocity { get; set; }
    
    // علاقة
    public virtual Session Session { get; set; } = null!;
}
