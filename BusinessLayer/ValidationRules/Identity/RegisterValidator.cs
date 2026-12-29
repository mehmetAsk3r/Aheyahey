using DtoLayer.Identity;
using DtoLayer.Subscription;
using FluentValidation;

namespace BusinessLayer.ValidationRules.Identity;

public sealed class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Subscription)
            .Must(plan => Enum.GetNames<PlanLevel>().Contains(plan, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Geçerli bir abonelik paketi seçin.");
        RuleFor(x => x.Password)
            .Must(p => !string.IsNullOrEmpty(p) && p.Any(char.IsUpper) && p.Any(char.IsLower) && p.Any(char.IsDigit)
                && p.Any(c => !char.IsLetterOrDigit(c)))
            .WithMessage("Büyük harf, küçük harf, rakam ve özel karakter kullanın.");
    }
}