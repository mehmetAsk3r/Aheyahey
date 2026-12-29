using DtoLayer.Licensing;

namespace BusinessLayer.Repositories.Licensing;

public interface IMusicLicenseRepository
{
    Task<LicenseInfo?> GetAsync(int assetId, CancellationToken ct);
    Task<LicenseResult> SaveAsync(int assetId, int actor, LicenseInput input, CancellationToken ct);
    Task<LicenseResult> DecideAsync(int assetId, int actor, ReviewInput input, CancellationToken ct);
    Task<IReadOnlyList<MusicLicenseDto>> ListAsync(int songId, CancellationToken cancellationToken);
}
