namespace DtoLayer.Catalog;

public sealed record GenreInput(string Name);
public sealed record GenreChoice(int Id, string Name);
public sealed record GenreSummary(int Id, string Name, int SongCount);
