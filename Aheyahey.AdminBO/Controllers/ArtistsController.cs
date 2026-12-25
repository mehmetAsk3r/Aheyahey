using Aheyahey.AdminBO.Models.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

// Örnek veriyle çalışır; kaydetme (POST) API bağlantısıyla eklenecek.
public sealed class ArtistsController : Controller
{
    public IActionResult Index(string? q)
    {
        var items = SampleData.Artists.Where(a => SampleData.Matches(q, a.Name, a.Note)).ToList();
        return View(new ListPage<ArtistRow>(items, SampleData.Artists.Count, q));
    }

    public IActionResult Create() => View("Form", new ArtistForm());

    public IActionResult Edit(int id)
    {
        var artist = SampleData.Artists.FirstOrDefault(a => a.Id == id);
        if (artist is null) return NotFound();
        return View("Form", new ArtistForm
        {
            Id = artist.Id,
            Name = artist.Name,
            Bio = SampleData.ArtistBios.GetValueOrDefault(artist.Id)
        });
    }
}
