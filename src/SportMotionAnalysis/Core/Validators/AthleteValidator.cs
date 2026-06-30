using FluentValidation;
using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Validators;

/// <summary>
/// FluentValidation — التحقق من بيانات الرياضي
/// </summary>
public class AthleteValidator : AbstractValidator<Athlete>
{
    public AthleteValidator()
    {
        RuleFor(a => a.Name)
            .NotEmpty().WithMessage("اسم الرياضي مطلوب")
            .MinimumLength(2).WithMessage("الاسم يجب أن يكون حرفين على الأقل")
            .MaximumLength(100).WithMessage("الاسم لا يتجاوز 100 حرف");

        RuleFor(a => a.Age)
            .InclusiveBetween(5, 100).When(a => a.Age.HasValue)
            .WithMessage("العمر يجب أن يكون بين 5 و100 سنة");

        RuleFor(a => a.Gender)
            .Must(g => g == null || g == "M" || g == "F")
            .WithMessage("الجنس: M للذكر أو F للأنثى");

        RuleFor(a => a.Weight)
            .InclusiveBetween(20f, 300f).When(a => a.Weight.HasValue)
            .WithMessage("الوزن يجب أن يكون بين 20 و300 كيلوغرام");

        RuleFor(a => a.Height)
            .InclusiveBetween(50f, 250f).When(a => a.Height.HasValue)
            .WithMessage("الطول يجب أن يكون بين 50 و250 سنتيمتر");

        RuleFor(a => a.Sport)
            .MaximumLength(100).When(a => a.Sport != null)
            .WithMessage("اسم الرياضة لا يتجاوز 100 حرف");

        RuleFor(a => a.UserId)
            .GreaterThan(0).WithMessage("يجب تحديد المستخدم المسؤول");
    }
}
