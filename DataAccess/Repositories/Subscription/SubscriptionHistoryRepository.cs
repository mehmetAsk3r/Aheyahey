using BusinessLayer.Repositories.Subscription;
using DataAccess.Context;
using DtoLayer.Subscription;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Subscription;

internal sealed class SubscriptionHistoryRepository(AheyaheyContext context) : ISubscriptionHistoryRepository
{
    public async Task<IReadOnlyList<SubscriptionHistoryDto>> ListAsync(int userId, CancellationToken cancellationToken) =>
        await context.SubscriptionHistories.AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.ChangedAt).ThenByDescending(x => x.Id)
            .Select(x => new SubscriptionHistoryDto(x.Id, (PlanLevel)x.PreviousLevel, (PlanLevel)x.NewLevel, x.ChangedAt))
            .ToListAsync(cancellationToken);
}
