using DtoLayer.Subscription;

namespace BusinessLayer.Repositories.Subscription;

public interface ISubscriptionHistoryRepository
{
    Task<IReadOnlyList<SubscriptionHistoryDto>> ListAsync(int userId, CancellationToken cancellationToken);
}
