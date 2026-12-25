using DtoLayer.Catalog;
using FluentValidation;

namespace BusinessLayer.ValidationRules.Catalog;

public sealed class SongInputValidator : AbstractValidator<SongInput>
{
    public SongInputValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AlbumId).GreaterThan(0);
        RuleFor(x => x.AudioAssetId).GreaterThan(0);
        RuleFor(x => x.RequiredLevel).IsInEnum();
        RuleFor(x => x.Duration).GreaterThanOrEqualTo(TimeSpan.FromSeconds(1)).LessThan(TimeSpan.FromDays(1));
        RuleFor(x => x.GenreIds).Must(ValidIds);
        RuleFor(x => x.FeaturedArtistIds).Must(ValidIds);
    }

    private static bool ValidIds(List<int> ids) =>
        ids != null && ids.Count <= 100 && ids.All(id => id > 0) && ids.Distinct().Count() == ids.Count;
}
