using BusinessLayer.Repositories.Licensing;
using DataAccess.Context;
using DtoLayer.Licensing;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Licensing;

internal sealed class MusicLicenseRepository(AheyaheyContext context) : IMusicLicenseRepository
{
    public async Task<IReadOnlyList<MusicLicenseDto>> ListAsync(int songId, CancellationToken cancellationToken) =>
        await context.MusicLicenses.AsNoTracking()
            .Where(x => x.SongId == songId)
            .OrderBy(x => x.Id)
            .Select(x => new MusicLicenseDto(x.Id, x.LicenseName, x.Creator, x.VerifiedAt))
            .ToListAsync(cancellationToken);
}
