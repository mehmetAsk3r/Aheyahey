using DtoLayer.Common;
using DtoLayer.Library;

namespace BusinessLayer.Repositories.Library;

public interface ILibraryRepository
{
    Task<PageResult<LibraryTrack>> FavoritesAsync(int userId, PageRequest page, CancellationToken ct);
    Task<bool> AddFavoriteAsync(int userId, int songId, CancellationToken ct);
    Task RemoveFavoriteAsync(int userId, int songId, CancellationToken ct);
    Task<PageResult<LibraryTrack>> HistoryAsync(int userId, PageRequest page, CancellationToken ct);
    Task ClearHistoryAsync(int userId, CancellationToken ct);
}
