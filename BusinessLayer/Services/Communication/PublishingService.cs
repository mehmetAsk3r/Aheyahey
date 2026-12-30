using BusinessLayer.Repositories.Communication;
using DtoLayer.Communication;
using System.Text.RegularExpressions;

namespace BusinessLayer.Services.Communication;

public sealed class PublishingService(IPublishingRepository repo, TimeProvider clock)
{
    public Task<PublishingPage> PageAsync(int page, CancellationToken ct) => repo.PageAsync(page, ct);

    public Task<int?> NoticeAsync(int id, NoticeInput input, int actor, CancellationToken ct)
    {
        if (input.ExpiresAt.HasValue && (!input.PublishAt.HasValue || input.ExpiresAt <= input.PublishAt))
            return Task.FromResult<int?>(0);
        return repo.NoticeAsync(id, input with { Title = input.Title.Trim(), Body = input.Body.Trim() }, actor, ct);
    }

    public Task<int?> BannerAsync(int id, BannerInput input, int actor, CancellationToken ct)
    {
        if (input.EndsAt <= input.StartsAt || !SafePath(input.TargetPath)) return Task.FromResult<int?>(0);
        return repo.BannerAsync(id, input with { AltText = input.AltText.Trim() }, actor, ct);
    }

    public static bool SafePath(string? path) => path is null ||
        Regex.IsMatch(path, @"\A/(?:[A-Za-z0-9_-]+(?:/[A-Za-z0-9_-]+)*)?\z", RegexOptions.NonBacktracking);

    public Task<long?> SendAsync(MessageInput input, int actor, CancellationToken ct) =>
        repo.SendAsync(input with { Title = input.Title.Trim(), Body = input.Body.Trim() }, actor, ct);
    public Task<List<InboxItem>> InboxAsync(int user, int page, CancellationToken ct) =>
        repo.InboxAsync(user, page, clock.GetUtcNow(), ct);
    public Task<bool> ReadAsync(int user, long id, CancellationToken ct) =>
        repo.ReadAsync(user, id, clock.GetUtcNow(), ct);
    public Task<int?> ImageAsync(int id, CancellationToken ct) => repo.ImageAsync(id, clock.GetUtcNow(), ct);
}
