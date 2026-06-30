namespace SportMotionAnalysis.Core.Enums;

/// <summary>
/// أدوار المستخدمين في النظام
/// </summary>
public enum UserRole
{
    Admin     = 0,   // مدير النظام — صلاحيات كاملة
    Professor = 1,   // أستاذ — يمكنه إدارة طلابه وجلساتهم
    Student   = 2    // طالب — يمكنه عرض جلساته فقط
}
