using BusinessLayer.Repositories.Management;
using DataAccess.Context;
using DtoLayer.Management;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Management;

internal sealed class BannerRepository(AheyaheyContext context) : IBannerRepository
{
    public async Task<IReadOnlyList<BannerDto>> ListAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        await context.Banners.AsNoTracking()
            .Where(x => x.IsActive && (x.StartsAt == null || x.StartsAt <= now) && (x.EndsAt == null || x.EndsAt > now))
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .Select(x => new BannerDto(x.Id, x.ImageUrl, x.AltText, x.TargetPath))
            .ToListAsync(cancellationToken);
}
