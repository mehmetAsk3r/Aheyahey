using DtoLayer.Subscription;

namespace BusinessLayer.Services.Subscription;

public interface ISubscriptionHistoryService
{
    Task<IReadOnlyList<SubscriptionHistoryDto>> ListAsync(int userId, CancellationToken cancellationToken);
}
