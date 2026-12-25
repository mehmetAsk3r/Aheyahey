using BusinessLayer.Repositories.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;
using EntityLayer.Entities.Catalog;

namespace BusinessLayer.Services.Catalog;

public enum GenreDeletion { Deleted, Missing, Linked }

public interface IGenreService
{
    Task<PageResult<GenreSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct);
    Task<GenreSummary?> GetAsync(int id, CancellationToken ct);
    Task<GenreSummary> CreateAsync(GenreInput input, CancellationToken ct);
    Task<bool> UpdateAsync(int id, GenreInput input, CancellationToken ct);
    Task<List<GenreChoice>> ChoicesAsync(CancellationToken ct);
    Task<GenreDeletion> DeleteAsync(int id, CancellationToken ct);
}

public sealed class GenreService(IGenreRepository repository) : IGenreService
{
    public Task<PageResult<GenreSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct) =>
        repository.SearchAsync(q?.Trim(), pagination, ct);

    public Task<GenreSummary?> GetAsync(int id, CancellationToken ct) => repository.DetailsAsync(id, ct);

    public async Task<GenreSummary> CreateAsync(GenreInput input, CancellationToken ct)
    {
        var genre = new Genre { Name = input.Name.Trim() };
        await repository.AddAsync(genre, ct);
        return new(genre.Id, genre.Name, 0);
    }

    public Task<bool> UpdateAsync(int id, GenreInput input, CancellationToken ct) =>
        repository.UpdateAsync([id], genre => genre.Name = input.Name.Trim(), ct);

    public async Task<GenreDeletion> DeleteAsync(int id, CancellationToken ct)
    {
        if (await repository.HasLinksAsync(id, ct)) return GenreDeletion.Linked;
        return await repository.DeleteAsync([id], ct) ? GenreDeletion.Deleted : GenreDeletion.Missing;
    }

    public Task<List<GenreChoice>> ChoicesAsync(CancellationToken ct) => repository.ChoicesAsync(ct);
}
