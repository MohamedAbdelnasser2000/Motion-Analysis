using SportMotionAnalysis.Core.Enums;

namespace SportMotionAnalysis.Core.Models;

/// <summary>
/// مستخدم النظام (Admin / Professor / Student)
/// </summary>
public class User
{
    public int Id { get; set; }

    /// <summary>اسم المستخدم للدخول</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>كلمة المرور مشفرة (BCrypt)</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>دور المستخدم</summary>
    public UserRole Role { get; set; } = UserRole.Student;

    /// <summary>الاسم الكامل بالعربية</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>البريد الإلكتروني</summary>
    public string? Email { get; set; }

    /// <summary>هل الحساب نشط؟</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>تاريخ إنشاء الحساب</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual ICollection<Athlete> Athletes { get; set; } = new List<Athlete>();
    public virtual ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
}
