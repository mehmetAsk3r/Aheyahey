using DtoLayer.Licensing;

namespace BusinessLayer.Repositories.Licensing;

public interface IMusicLicenseRepository
{
    Task<IReadOnlyList<MusicLicenseDto>> ListAsync(int songId, CancellationToken cancellationToken);
}
