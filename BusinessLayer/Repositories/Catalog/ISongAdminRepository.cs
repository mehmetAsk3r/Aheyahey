using DtoLayer.Catalog;
using DtoLayer.Common;
using DtoLayer.Subscription;
using EntityLayer.Entities.Catalog;

namespace BusinessLayer.Repositories.Catalog;

public interface ISongAdminRepository
{
    Task<PageResult<SongDto>> SearchAsync(PageRequest pagination, string? q, int? albumId, PlanLevel? plan, CancellationToken ct);
    Task<List<AlbumChoice>> AlbumsAsync(CancellationToken ct);
    Task<SongDetails?> DetailsAsync(int id, CancellationToken ct);
    Task<string?> ResolveAudioAsync(SongInput input, CancellationToken ct);
    Task<Song?> LoadAsync(int id, CancellationToken ct);
    Task<bool> IsReferencedAsync(int id, CancellationToken ct);
    Task SaveAsync(Song song, bool delete, CancellationToken ct);
}
