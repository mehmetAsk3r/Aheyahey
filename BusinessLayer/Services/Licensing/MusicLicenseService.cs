using BusinessLayer.Repositories.Licensing;
using DtoLayer.Licensing;

namespace BusinessLayer.Services.Licensing;

public sealed class MusicLicenseService(IMusicLicenseRepository repository) : IMusicLicenseService
{
    public Task<IReadOnlyList<MusicLicenseDto>> ListAsync(int songId, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(songId);
        return repository.ListAsync(songId, cancellationToken);
    }
}
