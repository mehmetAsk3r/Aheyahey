using BusinessLayer.Repositories.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;
using DtoLayer.Subscription;
using EntityLayer.Entities.Catalog;
using EntityLayer.Enums;

namespace BusinessLayer.Services.Catalog;

public enum SongDeletion { Missing, Linked, Deleted }

public sealed class SongAdminService(ISongAdminRepository repository)
{
    public Task<PageResult<SongDto>> SearchAsync(PageRequest pagination, string? q, int? albumId, PlanLevel? plan, CancellationToken ct) =>
        repository.SearchAsync(pagination, q?.Trim(), albumId, plan, ct);

    public Task<List<AlbumChoice>> AlbumsAsync(CancellationToken ct) => repository.AlbumsAsync(ct);
    public Task<SongDetails?> DetailsAsync(int id, CancellationToken ct) => repository.DetailsAsync(id, ct);

    public async Task<int?> SaveAsync(int? id, SongInput input, CancellationToken ct)
    {
        var song = id.HasValue ? await repository.LoadAsync(id.Value, ct) :
            new Song { Title = input.Title, AudioUrl = "", RequiredLevel = (SubscriptionLevel)input.RequiredLevel };
        if (song == null) return null;
        var key = await repository.ResolveAudioAsync(input, ct);
        if (key == null) return 0;

        song.Title = input.Title.Trim();
        song.AlbumId = input.AlbumId;
        song.Duration = input.Duration;
        song.RequiredLevel = (SubscriptionLevel)input.RequiredLevel;
        song.AudioAssetId = input.AudioAssetId;
        song.AudioUrl = key;
        foreach (var link in song.SongGenres.Where(g => !input.GenreIds.Contains(g.GenreId)).ToList())
            song.SongGenres.Remove(link);
        foreach (var genre in input.GenreIds.Except(song.SongGenres.Select(g => g.GenreId)))
            song.SongGenres.Add(new SongGenre { GenreId = genre });
        foreach (var link in song.SongArtists.Where(a => !input.FeaturedArtistIds.Contains(a.ArtistId)).ToList())
            song.SongArtists.Remove(link);
        foreach (var artist in input.FeaturedArtistIds.Except(song.SongArtists.Select(a => a.ArtistId)))
            song.SongArtists.Add(new SongArtist { ArtistId = artist });

        await repository.SaveAsync(song, false, ct);
        return song.Id;
    }

    public async Task<SongDeletion> DeleteAsync(int id, CancellationToken ct)
    {
        var song = await repository.LoadAsync(id, ct);
        if (song == null) return SongDeletion.Missing;
        if (await repository.IsReferencedAsync(id, ct)) return SongDeletion.Linked;
        await repository.SaveAsync(song, true, ct);
        return SongDeletion.Deleted;
    }
}
