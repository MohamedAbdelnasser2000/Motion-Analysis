namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// بيانات مركز الثقل لكل Frame
/// </summary>
public class CenterOfMassData
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
    
    /// <summary>كتلة الجسم بالكيلوجرام</summary>
    public float BodyMassKg { get; set; }
    
    /// <summary>الزمن بالثواني</summary>
    public float Timestamp { get; set; }
    
    // علاقة
    public virtual Session Session { get; set; } = null!;
}
