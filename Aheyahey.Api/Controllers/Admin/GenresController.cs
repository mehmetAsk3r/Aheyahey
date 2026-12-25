using BusinessLayer.Services.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Admin;

[ApiController, Authorize(Policy = "AdminOnly"), Route("api/admin/genres")]
public sealed class GenresController(IGenreService service) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<GenreSummary>> List([FromQuery] PageRequest pagination, string? q, CancellationToken ct) =>
        service.SearchAsync(q, pagination, ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GenreSummary>> Get(int id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } genre ? Ok(genre) : NotFound();

    [HttpGet("options")]
    public Task<List<GenreChoice>> Options(CancellationToken ct) => service.ChoicesAsync(ct);

    [HttpPost]
    public async Task<ActionResult<GenreSummary>> Create(GenreInput input, CancellationToken ct)
    {
        var genre = await service.CreateAsync(input, ct);
        return CreatedAtAction(nameof(Get), new { genre.Id }, genre);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, GenreInput input, CancellationToken ct) =>
        await service.UpdateAsync(id, input, ct) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) switch
        {
            GenreDeletion.Deleted => NoContent(),
            GenreDeletion.Linked => Problem(statusCode: 409, title: "Bağlı kayıtları olan tür silinemez."),
            _ => NotFound()
        };
}
