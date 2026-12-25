using Aheyahey.AdminBO.Models.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

// Örnek veriyle çalışır; kaydetme (POST) API bağlantısıyla eklenecek.
public sealed class AlbumsController : Controller
{
    public IActionResult Index(string? q)
    {
        var items = SampleData.Albums.Where(a => SampleData.Matches(q, a.Title, a.ArtistName)).ToList();
        return View(new ListPage<AlbumRow>(items, SampleData.Albums.Count, q));
    }

    public IActionResult Create(int? artistId) =>
        View("Form", new AlbumForm { ArtistId = artistId, Artists = SampleData.ArtistOptions });

    public IActionResult Edit(int id)
    {
        var album = SampleData.Albums.FirstOrDefault(a => a.Id == id);
        if (album is null) return NotFound();
        return View("Form", new AlbumForm
        {
            Id = album.Id,
            Title = album.Title,
            ArtistId = album.ArtistId,
            ReleaseYear = album.ReleaseYear,
            Artists = SampleData.ArtistOptions
        });
    }
}
