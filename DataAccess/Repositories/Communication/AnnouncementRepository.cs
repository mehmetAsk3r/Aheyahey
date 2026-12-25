using BusinessLayer.Repositories.Communication;
using DataAccess.Context;
using DtoLayer.Communication;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Communication;

internal sealed class AnnouncementRepository(AheyaheyContext context) : IAnnouncementRepository
{
    public async Task<IReadOnlyList<AnnouncementDto>> ListAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        await context.Announcements.AsNoTracking()
            .Where(x => x.PublishAt <= now && (x.ExpiresAt == null || x.ExpiresAt > now))
            .OrderByDescending(x => x.PublishAt).ThenByDescending(x => x.Id)
            .Select(x => new AnnouncementDto(x.Id, x.Title, x.Body))
            .ToListAsync(cancellationToken);
}
