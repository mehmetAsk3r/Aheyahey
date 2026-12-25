using EntityLayer.Entities.Media;
namespace EntityLayer.Entities.Catalog;

public sealed class Album
{
    public int Id { get; set; }
    public int? CoverAssetId { get; set; }
    public MediaAsset? CoverAsset { get; set; }
    public required string Title { get; set; }
    public string? CoverImageUrl { get; set; }
    public int ReleaseYear { get; set; }
    public int ArtistId { get; set; }
    public Artist Artist { get; set; } = null!;
    public ICollection<Song> Songs { get; } = new List<Song>();
}
