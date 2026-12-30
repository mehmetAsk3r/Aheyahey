using BusinessLayer.Repositories.Management;
using BusinessLayer.Services.Communication;
using DataAccess.Repositories.Communication;
using DataAccess.Context;
using DataAccess.Repositories.Common;
using EntityLayer.Entities.Management;
using DtoLayer.Management;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Management;

internal sealed class BannerRepository(AheyaheyContext context)
    : GenericRepository<Banner>(context), IBannerRepository
{
    public async Task<IReadOnlyList<BannerDto>> ListAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        await Query
            .Visible(now)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .Select(x => new BannerDto(x.Id, $"/api/banners/{x.ImageAssetId}/image", x.AltText,
                PublishingService.SafePath(x.TargetPath) ? x.TargetPath : null))
            .ToListAsync(cancellationToken);
}
