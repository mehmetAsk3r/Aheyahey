using BusinessLayer.Repositories.Library;
using DtoLayer.Common;
using DtoLayer.Library;

namespace BusinessLayer.Services.Library;

public sealed class LibraryService(ILibraryRepository repository) : ILibraryService
{
    public Task<PageResult<LibraryTrack>> FavoritesAsync(int userId, PageRequest page, CancellationToken ct) =>
        repository.FavoritesAsync(userId, page, ct);

    public Task<bool> AddFavoriteAsync(int userId, int songId, CancellationToken ct) =>
        repository.AddFavoriteAsync(userId, songId, ct);

    public Task RemoveFavoriteAsync(int userId, int songId, CancellationToken ct) =>
        repository.RemoveFavoriteAsync(userId, songId, ct);

    public Task<PageResult<LibraryTrack>> HistoryAsync(int userId, PageRequest page, CancellationToken ct) =>
        repository.HistoryAsync(userId, page, ct);

    public Task ClearHistoryAsync(int userId, CancellationToken ct) =>
        repository.ClearHistoryAsync(userId, ct);
}
