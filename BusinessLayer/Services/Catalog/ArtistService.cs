using BusinessLayer.Repositories.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;
using EntityLayer.Entities.Catalog;

namespace BusinessLayer.Services.Catalog;

public enum ArtistDeletion { Deleted, Missing, Linked }

public interface IArtistService
{
    Task<PageResult<ArtistSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct);
    Task<ArtistDetails?> GetAsync(int id, CancellationToken ct);
    Task<ArtistDetails> CreateAsync(ArtistInput input, CancellationToken ct);
    Task<bool> UpdateAsync(int id, ArtistInput input, CancellationToken ct);
    Task<ArtistDeletion> DeleteAsync(int id, CancellationToken ct);
}

public sealed class ArtistService(IArtistRepository repository) : IArtistService
{
    public Task<PageResult<ArtistSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct) =>
        repository.SearchAsync(q?.Trim(), pagination, ct);

    public Task<ArtistDetails?> GetAsync(int id, CancellationToken ct) => repository.DetailsAsync(id, ct);

    public async Task<ArtistDetails> CreateAsync(ArtistInput input, CancellationToken ct)
    {
        var artist = new Artist { Name = input.Name.Trim(), Bio = Clean(input.Bio), ImageUrl = Clean(input.ImageUrl), ImageAssetId = input.ImageAssetId };
        await repository.AddAsync(artist, ct);
        return new(artist.Id, artist.Name, artist.Bio, artist.ImageUrl, artist.ImageAssetId, []);
    }

    public Task<bool> UpdateAsync(int id, ArtistInput input, CancellationToken ct) =>
        repository.UpdateAsync([id], artist =>
        {
            artist.Name = input.Name.Trim();
            artist.Bio = Clean(input.Bio);
            artist.ImageUrl = Clean(input.ImageUrl);
            artist.ImageAssetId = input.ImageAssetId;
        }, ct);

    public async Task<ArtistDeletion> DeleteAsync(int id, CancellationToken ct)
    {
        if (await repository.HasLinksAsync(id, ct)) return ArtistDeletion.Linked;
        return await repository.DeleteAsync([id], ct) ? ArtistDeletion.Deleted : ArtistDeletion.Missing;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
