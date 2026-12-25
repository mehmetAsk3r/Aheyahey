using BusinessLayer.Repositories.Subscription;
using DtoLayer.Subscription;

namespace BusinessLayer.Services.Subscription;

public sealed class SubscriptionHistoryService(ISubscriptionHistoryRepository repository) : ISubscriptionHistoryService
{
    public Task<IReadOnlyList<SubscriptionHistoryDto>> ListAsync(int userId, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        return repository.ListAsync(userId, cancellationToken);
    }
}
