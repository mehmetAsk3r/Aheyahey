using BusinessLayer.Repositories.Communication;
using DataAccess.Context;
using DataAccess.Repositories.Common;
using EntityLayer.Entities.Communication;
using DtoLayer.Communication;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Communication;

internal sealed class AnnouncementRepository(AheyaheyContext context)
    : GenericRepository<Announcement>(context), IAnnouncementRepository
{
    public async Task<IReadOnlyList<AnnouncementDto>> ListAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        await Query
            .Where(x => x.PublishAt <= now && (x.ExpiresAt == null || x.ExpiresAt > now))
            .OrderByDescending(x => x.PublishAt).ThenByDescending(x => x.Id)
            .Select(x => new AnnouncementDto(x.Id, x.Title, x.Body))
            .ToListAsync(cancellationToken);
}
