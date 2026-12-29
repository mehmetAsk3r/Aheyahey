using DtoLayer.Catalog;
using EntityLayer.Entities.Catalog;
using EntityLayer.Enums;

namespace DataAccess.Repositories.Catalog;

internal static class SongSearch
{
    internal static IQueryable<Song> Apply(this IQueryable<Song> query, SongFilter filter)
    {
        if (filter.Q?.Trim() is { Length: > 0 } q)
            query = query.Where(s => s.Title.Contains(q) || s.Album.Title.Contains(q) ||
                s.Album.Artist.Name.Contains(q) || s.SongArtists.Any(a => a.Artist.Name.Contains(q)) ||
                s.SongGenres.Any(g => g.Genre.Name.Contains(q)));
        if (filter.Title?.Trim() is { Length: > 0 } title)
            query = query.Where(s => s.Title.Contains(title));
        if (filter.Artist?.Trim() is { Length: > 0 } artist)
            query = query.Where(s => s.Album.Artist.Name.Contains(artist) ||
                s.SongArtists.Any(a => a.Artist.Name.Contains(artist)));
        if (filter.Album?.Trim() is { Length: > 0 } album)
            query = query.Where(s => s.Album.Title.Contains(album));
        if (filter.Genre?.Trim() is { Length: > 0 } genre)
            query = query.Where(s => s.SongGenres.Any(g => g.Genre.Name.Contains(genre)));
        if (filter.ArtistId is int artistId)
            query = query.Where(s => s.Album.ArtistId == artistId || s.SongArtists.Any(a => a.ArtistId == artistId));
        if (filter.AlbumId is int albumId) query = query.Where(s => s.AlbumId == albumId);
        if (filter.GenreId is int genreId)
            query = query.Where(s => s.SongGenres.Any(g => g.GenreId == genreId));
        if (filter.Plan.HasValue)
        {
            var level = (SubscriptionLevel)filter.Plan.Value;
            query = query.Where(s => s.RequiredLevel == level);
        }
        return query;
    }

    internal static IOrderedQueryable<Song> OrderForCatalog(this IQueryable<Song> songs, SongSort sort) =>
        (sort switch
        {
            SongSort.Artist => songs.OrderBy(s => s.Album.Artist.Name).ThenBy(s => s.Title),
            SongSort.Album => songs.OrderBy(s => s.Album.Title).ThenBy(s => s.Title),
            SongSort.Popular => songs.OrderByDescending(s => s.PlayCount),
            SongSort.Newest => songs.OrderByDescending(s => s.Album.ReleaseYear).ThenByDescending(s => s.Id),
            _ => songs.OrderBy(s => s.Title)
        }).ThenBy(s => s.Id);
}
