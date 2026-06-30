using FluentValidation;
using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Validators;

/// <summary>
/// FluentValidation — التحقق من بيانات المستخدم
/// </summary>
public class UserValidator : AbstractValidator<User>
{
    public UserValidator()
    {
        RuleFor(u => u.Username)
            .NotEmpty().WithMessage("اسم المستخدم مطلوب")
            .MinimumLength(3).WithMessage("اسم المستخدم 3 أحرف على الأقل")
            .MaximumLength(50).WithMessage("اسم المستخدم لا يتجاوز 50 حرفاً")
            .Matches(@"^[a-zA-Z0-9_\.]+$").WithMessage("اسم المستخدم: أحرف إنجليزية وأرقام وشرطة سفلية فقط");

        RuleFor(u => u.FullName)
            .NotEmpty().WithMessage("الاسم الكامل مطلوب")
            .MinimumLength(2).WithMessage("الاسم الكامل حرفين على الأقل")
            .MaximumLength(100).WithMessage("الاسم الكامل لا يتجاوز 100 حرف");

        RuleFor(u => u.Email)
            .EmailAddress().When(u => !string.IsNullOrEmpty(u.Email))
            .WithMessage("البريد الإلكتروني غير صالح");

        RuleFor(u => u.PasswordHash)
            .NotEmpty().WithMessage("كلمة المرور مطلوبة");
    }
}

/// <summary>
/// Validator لكلمة المرور الخام (قبل الـ Hash)
/// </summary>
public class PasswordValidator : AbstractValidator<string>
{
    public PasswordValidator()
    {
        RuleFor(p => p)
            .NotEmpty().WithMessage("كلمة المرور مطلوبة")
            .MinimumLength(6).WithMessage("كلمة المرور 6 أحرف على الأقل")
            .MaximumLength(100).WithMessage("كلمة المرور لا تتجاوز 100 حرف");
    }
}
