using DtoLayer.Catalog;
using FluentValidation;

namespace BusinessLayer.ValidationRules.Catalog;

public sealed class GenreValidator : AbstractValidator<GenreInput>
{
    public GenreValidator()
    {
        RuleFor(g => g.Name).NotEmpty().MaximumLength(100);
    }
}
