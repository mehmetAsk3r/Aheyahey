using DtoLayer.Catalog;
using FluentValidation;

namespace BusinessLayer.ValidationRules.Catalog;

public sealed class AlbumValidator : AbstractValidator<AlbumInput>
{
    public AlbumValidator(BusinessLayer.Repositories.Media.IMediaRepository media, BusinessLayer.Repositories.Catalog.IAlbumRepository repository)
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ReleaseYear).InclusiveBetween(1, 9999);
        RuleFor(x => x.ArtistId).GreaterThan(0).MustAsync((id, ct) => repository.ArtistExistsAsync(id, ct))
            .WithMessage("Geçerli bir sanatçı seçin.");
        RuleFor(x => x.CoverAssetId)
            .MustAsync((id, ct) => media.IsImageAsync(id!.Value, ct))
            .When(x => x.CoverAssetId.HasValue).WithMessage("Kütüphaneden bir görsel seçin.");
        RuleFor(x => x.CoverImageUrl).MaximumLength(1024)
            .Must(url => string.IsNullOrWhiteSpace(url) ||
                Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) &&
                uri.Scheme == Uri.UriSchemeHttps && uri.UserInfo.Length == 0 && uri.Host.Length > 0)
            .WithMessage("Kapak için geçerli bir HTTPS adresi girin.");
    }
}
