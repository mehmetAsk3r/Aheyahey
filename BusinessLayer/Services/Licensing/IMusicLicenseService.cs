using DtoLayer.Licensing;

namespace BusinessLayer.Services.Licensing;

public interface IMusicLicenseService
{
    Task<IReadOnlyList<MusicLicenseDto>> ListAsync(int songId, CancellationToken cancellationToken);
}
