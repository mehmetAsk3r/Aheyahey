namespace DtoLayer.Catalog;

public sealed record ArtistChoice(int Id, string Name);
public sealed record AlbumInput(string Title, int ArtistId, int ReleaseYear, string? CoverImageUrl = null, int? CoverAssetId = null);
public sealed record AlbumSummary(int Id, string Title, string ArtistName, int ReleaseYear, int SongCount, int? CoverAssetId);
public sealed record AlbumDetails(int Id, string Title, int ArtistId, int ReleaseYear, string? CoverImageUrl, int? CoverAssetId, List<string> Songs);
