using DtoLayer.Catalog;
using FluentValidation;

namespace BusinessLayer.ValidationRules.Catalog;

public sealed class ArtistValidator : AbstractValidator<ArtistInput>
{
    public ArtistValidator(BusinessLayer.Repositories.Media.IMediaRepository media)
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Bio).MaximumLength(4000);
        RuleFor(x => x.ImageAssetId)
            .MustAsync((id, ct) => media.IsImageAsync(id!.Value, ct))
            .When(x => x.ImageAssetId.HasValue).WithMessage("Kütüphaneden bir görsel seçin.");
        RuleFor(x => x.ImageUrl).MaximumLength(1024)
            .Must(url => string.IsNullOrWhiteSpace(url) ||
                Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) &&
                uri.Scheme == Uri.UriSchemeHttps && uri.UserInfo.Length == 0 && uri.Host.Length > 0)
            .WithMessage("Fotoğraf için geçerli bir HTTPS adresi girin.");
    }
}
