namespace SportMotionAnalysis.Core.Enums;

/// <summary>
/// أنواع الحركات الرياضية المدعومة
/// </summary>
public enum MovementType
{
    General   = 0,   // عام
    Squat     = 1,   // القرفصاء
    Running   = 2,   // الجري
    Throw     = 3,   // الرمي
    Jump      = 4,   // القفز
    Kick      = 5,   // الركل
    Swim      = 6,   // السباحة
    Custom    = 99   // مخصص
}
