namespace DtoLayer.Catalog;

public sealed record ArtistInput(string Name, string? Bio = null, string? ImageUrl = null, int? ImageAssetId = null);
public sealed record ArtistSummary(int Id, string Name, int AlbumCount, int SongCount, int FollowerCount, int? ImageAssetId)
{
    public bool CanDelete => AlbumCount == 0 && SongCount == 0 && FollowerCount == 0;
}
public sealed record ArtistAlbum(int Id, string Title, int ReleaseYear);
public sealed record ArtistDetails(int Id, string Name, string? Bio, string? ImageUrl, int? ImageAssetId, List<ArtistAlbum> Albums);
