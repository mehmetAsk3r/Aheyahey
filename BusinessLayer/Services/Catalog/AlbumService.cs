using BusinessLayer.Repositories.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;
using EntityLayer.Entities.Catalog;

namespace BusinessLayer.Services.Catalog;

public enum AlbumDeletion { Deleted, Missing, Linked }

public interface IAlbumService
{
    Task<PageResult<AlbumSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct);
    Task<AlbumDetails?> GetAsync(int id, CancellationToken ct);
    Task<AlbumDetails> CreateAsync(AlbumInput input, CancellationToken ct);
    Task<bool> UpdateAsync(int id, AlbumInput input, CancellationToken ct);
    Task<List<ArtistChoice>> ArtistsAsync(CancellationToken ct);
    Task<AlbumDeletion> DeleteAsync(int id, CancellationToken ct);
}

public sealed class AlbumService(IAlbumRepository repository) : IAlbumService
{
    public Task<PageResult<AlbumSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct) =>
        repository.SearchAsync(q?.Trim(), pagination, ct);

    public Task<AlbumDetails?> GetAsync(int id, CancellationToken ct) => repository.DetailsAsync(id, ct);

    public async Task<AlbumDetails> CreateAsync(AlbumInput input, CancellationToken ct)
    {
        var album = new Album { Title = input.Title.Trim(), ReleaseYear = input.ReleaseYear, ArtistId = input.ArtistId, CoverImageUrl = Clean(input.CoverImageUrl), CoverAssetId = input.CoverAssetId };
        await repository.AddAsync(album, ct);
        return new(album.Id, album.Title, album.ArtistId, album.ReleaseYear, album.CoverImageUrl, album.CoverAssetId, []);
    }

    public Task<bool> UpdateAsync(int id, AlbumInput input, CancellationToken ct) =>
        repository.UpdateAsync([id], album =>
        {
            album.Title = input.Title.Trim();
            album.ReleaseYear = input.ReleaseYear;
            album.ArtistId = input.ArtistId;
            album.CoverImageUrl = Clean(input.CoverImageUrl);
            album.CoverAssetId = input.CoverAssetId;
        }, ct);

    public async Task<AlbumDeletion> DeleteAsync(int id, CancellationToken ct)
    {
        if (await repository.HasLinksAsync(id, ct)) return AlbumDeletion.Linked;
        return await repository.DeleteAsync([id], ct) ? AlbumDeletion.Deleted : AlbumDeletion.Missing;
    }

    public Task<List<ArtistChoice>> ArtistsAsync(CancellationToken ct) => repository.ArtistsAsync(ct);

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
