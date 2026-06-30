using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Interfaces;

/// <summary>
/// واجهة خدمة المصادقة وإدارة المستخدمين
/// </summary>
public interface IAuthService
{
    /// <summary>المستخدم الحالي المسجل دخوله</summary>
    User? CurrentUser { get; }

    /// <summary>هل يوجد مستخدم مسجل دخول؟</summary>
    bool IsLoggedIn { get; }

    /// <summary>
    /// تسجيل الدخول — يتحقق من Username + Password
    /// </summary>
    Task<LoginResult> LoginAsync(string username, string password);

    /// <summary>تسجيل الخروج</summary>
    void Logout();

    /// <summary>إنشاء مستخدم جديد</summary>
    Task<User> CreateUserAsync(string username, string password, UserRole role, string fullName, string? email = null);

    /// <summary>تغيير كلمة مرور مستخدم</summary>
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

    /// <summary>التحقق من صلاحية المستخدم الحالي</summary>
    bool HasPermission(UserRole minimumRole);

    /// <summary>Hash كلمة المرور</summary>
    string HashPassword(string password);

    /// <summary>التحقق من كلمة المرور</summary>
    bool VerifyPassword(string password, string hash);
}

/// <summary>
/// نتيجة محاولة تسجيل الدخول
/// </summary>
public record LoginResult(
    bool Success,
    User? User,
    string? ErrorMessage
);
