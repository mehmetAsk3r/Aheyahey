using DtoLayer.Communication;

namespace BusinessLayer.Repositories.Communication;

public interface IPublishingRepository
{
    Task<PublishingPage> PageAsync(int page, CancellationToken ct);
    Task<int?> NoticeAsync(int id, NoticeInput input, int actor, CancellationToken ct);
    Task<int?> BannerAsync(int id, BannerInput input, int actor, CancellationToken ct);
    Task<long?> SendAsync(MessageInput input, int actor, CancellationToken ct);
    Task<List<InboxItem>> InboxAsync(int user, int page, DateTimeOffset now, CancellationToken ct);
    Task<bool> ReadAsync(int user, long id, DateTimeOffset now, CancellationToken ct);
    Task<int?> ImageAsync(int id, DateTimeOffset now, CancellationToken ct);
}
