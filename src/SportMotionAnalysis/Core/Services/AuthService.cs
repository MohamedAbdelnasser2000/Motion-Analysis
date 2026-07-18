using Microsoft.EntityFrameworkCore;
using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Data;

namespace SportMotionAnalysis.Core.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private User? _currentUser;

    public User? CurrentUser => _currentUser;
    public bool IsLoggedIn => _currentUser != null;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<LoginResult> LoginAsync(string username, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user == null)
        {
            return new LoginResult(false, null, "اسم المستخدم غير صحيح");
        }

        if (!VerifyPassword(password, user.PasswordHash))
        {
            return new LoginResult(false, null, "كلمة المرور غير صحيحة");
        }

        if (!user.IsActive)
        {
            return new LoginResult(false, null, "الحساب غير نشط. يرجى مراجعة المسؤول.");
        }

        // تسجيل نشاط تسجيل الدخول
        _context.ActivityLogs.Add(new ActivityLog
        {
            UserId = user.Id,
            Action = "تسجيل دخول",
            Details = "تسجيل دخول ناجح للنظام",
            Timestamp = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        _currentUser = user;

        return new LoginResult(true, user, null);
    }

    public void Logout()
    {
        if (_currentUser != null)
        {
            _context.ActivityLogs.Add(new ActivityLog
            {
                UserId = _currentUser.Id,
                Action = "تسجيل خروج",
                Details = "تم تسجيل الخروج",
                Timestamp = DateTime.UtcNow
            });
            _context.SaveChanges();
        }
        _currentUser = null;
    }

    public async Task<User> CreateUserAsync(string username, string password, UserRole role, string fullName, string? email = null)
    {
        if (await _context.Users.AnyAsync(u => u.Username == username))
            throw new Exception("اسم المستخدم موجود مسبقاً");

        var user = new User
        {
            Username = username,
            PasswordHash = HashPassword(password),
            Role = role,
            FullName = fullName,
            Email = email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        if (!VerifyPassword(currentPassword, user.PasswordHash))
            return false;

        user.PasswordHash = HashPassword(newPassword);
        await _context.SaveChangesAsync();
        return true;
    }

    public bool HasPermission(UserRole minimumRole)
    {
        if (_currentUser == null) return false;
        
        // الأقل في القيمة هو الأعلى صلاحية
        // Admin = 0, Professor = 1, Student = 2
        return _currentUser.Role <= minimumRole;
    }

    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string hash)
    {
        // يسمح بالاعتماد على seed حساب المدير حتى يتم استبداله بكلمة مرور فعلية من أول تشغيل
        if (hash.Contains("SEED_PLACEHOLDER") && password == "Admin@123") return true;

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch
        {
            return false;
        }
    }
}
