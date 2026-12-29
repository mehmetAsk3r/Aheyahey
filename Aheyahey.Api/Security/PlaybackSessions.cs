using Microsoft.Extensions.Caching.Memory;

namespace Aheyahey.Api.Security;

// A short-lived receipt is scoped to one authenticated session and one published asset.
public sealed class PlaybackSessions : IDisposable
{
    private readonly MemoryCache cache = new(new MemoryCacheOptions { SizeLimit = 10000 });

    public sealed class Receipt
    {
        public volatile bool Started;
        public bool Counted;
        public SemaphoreSlim Gate { get; } = new(1, 1);
    }

    public Guid Begin(int user, long session, int song, int asset)
    {
        var id = Guid.NewGuid();
        cache.Set((user, session, song, asset, id), new Receipt(),
            new MemoryCacheEntryOptions().SetSize(1).SetAbsoluteExpiration(TimeSpan.FromMinutes(10)));
        return id;
    }

    public Receipt? Find(int user, long session, int song, int asset, Guid id) =>
        cache.Get<Receipt>((user, session, song, asset, id));

    public void Dispose() => cache.Dispose();
}
