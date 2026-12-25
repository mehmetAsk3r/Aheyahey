using Aheyahey.AdminBO.Models.Catalog;
using Aheyahey.AdminBO.Models.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

// Örnek veriyle çalışır; kaydetme (POST) API bağlantısıyla eklenecek.
public sealed class SongsController : Controller
{
    public IActionResult Index(string? q, int? albumId, PlanLevel? plan)
    {
        var items = SampleData.Songs
            .Where(s => SampleData.Matches(q, s.Title, s.ArtistName, s.AlbumTitle))
            .Where(s => albumId is null || s.AlbumId == albumId)
            .Where(s => plan is null || s.RequiredLevel == plan)
            .ToList();
        ViewData["Albums"] = SampleData.AlbumOptions;
        return View(new ListPage<SongRow>(items, SampleData.Songs.Count, q, plan, albumId));
    }

    public IActionResult Create() => View("Form", Fill(new SongForm()));

    public IActionResult Edit(int id)
    {
        var song = SampleData.Songs.FirstOrDefault(s => s.Id == id);
        if (song is null) return NotFound();
        return View("Form", Fill(new SongForm
        {
            Id = song.Id,
            Title = song.Title,
            AlbumId = song.AlbumId,
            Duration = song.Duration.ToString(@"mm\:ss"),
            RequiredLevel = song.RequiredLevel
        }));
    }

    private static SongForm Fill(SongForm form)
    {
        form.Albums = SampleData.AlbumOptions;
        form.Genres = SampleData.Genres;
        form.Artists = SampleData.ArtistOptions;
        return form;
    }
}
