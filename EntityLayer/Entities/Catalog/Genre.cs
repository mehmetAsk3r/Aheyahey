namespace EntityLayer.Entities.Catalog;

public sealed class Genre
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public ICollection<SongGenre> SongGenres { get; } = new List<SongGenre>();
}
