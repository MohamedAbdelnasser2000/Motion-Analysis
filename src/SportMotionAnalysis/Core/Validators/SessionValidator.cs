using FluentValidation;
using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Validators;

/// <summary>
/// FluentValidation — التحقق من بيانات الجلسة
/// </summary>
public class SessionValidator : AbstractValidator<Session>
{
    public SessionValidator()
    {
        RuleFor(s => s.AthleteId)
            .GreaterThan(0).WithMessage("يجب اختيار رياضي");

        RuleFor(s => s.CreatedBy)
            .GreaterThan(0).WithMessage("يجب تحديد المستخدم المنشئ");

        RuleFor(s => s.Score)
            .InclusiveBetween(0f, 100f).When(s => s.Score.HasValue)
            .WithMessage("الدرجة يجب أن تكون بين 0 و100");

        RuleFor(s => s.DurationSeconds)
            .GreaterThan(0).When(s => s.DurationSeconds.HasValue)
            .WithMessage("مدة الجلسة يجب أن تكون أكبر من الصفر");

        RuleFor(s => s.Notes)
            .MaximumLength(1000).When(s => s.Notes != null)
            .WithMessage("الملاحظات لا تتجاوز 1000 حرف");

        RuleFor(s => s.VideoPath)
            .Must(BeValidPath).When(s => s.VideoPath != null)
            .WithMessage("مسار الفيديو غير صالح");
    }

    private static bool BeValidPath(string? path)
    {
        if (string.IsNullOrEmpty(path)) return true;
        try
        {
            Path.GetFullPath(path);
            return true;
        }
        catch { return false; }
    }
}
