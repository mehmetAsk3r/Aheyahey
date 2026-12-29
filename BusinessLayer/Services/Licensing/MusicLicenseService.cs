using BusinessLayer.Repositories.Licensing;
using DtoLayer.Licensing;

namespace BusinessLayer.Services.Licensing;

public sealed class MusicLicenseService(IMusicLicenseRepository repository) : IMusicLicenseService
{
    public Task<LicenseInfo?> GetAsync(int assetId, CancellationToken ct) => repository.GetAsync(assetId, ct);

    private static bool ValidUrl(string url) => Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
        && uri.Scheme == Uri.UriSchemeHttps && uri.UserInfo.Length == 0 && uri.Host.Length > 0;

    public Task<LicenseResult> SaveAsync(int assetId, int actor, LicenseInput input, CancellationToken ct) =>
        ValidUrl(input.SourceUrl) && ValidUrl(input.LicenseUrl)
            ? repository.SaveAsync(assetId, actor, input, ct)
            : Task.FromResult(LicenseResult.Invalid);

    public Task<LicenseResult> DecideAsync(int assetId, int actor, ReviewInput input, CancellationToken ct) =>
        input.Decision switch
        {
            "approve" when input.RightsConfirmed => repository.DecideAsync(assetId, actor, input, ct),
            "reject" or "withdraw" when !string.IsNullOrWhiteSpace(input.Note) =>
                repository.DecideAsync(assetId, actor, input, ct),
            _ => Task.FromResult(LicenseResult.Invalid)
        };

    public Task<IReadOnlyList<MusicLicenseDto>> ListAsync(int songId, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(songId);
        return repository.ListAsync(songId, cancellationToken);
    }
}
