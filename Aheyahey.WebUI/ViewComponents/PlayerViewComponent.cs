using Aheyahey.WebUI.Models;
using Aheyahey.WebUI.Services;
using DtoLayer.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.WebUI.ViewComponents;

public sealed class PlayerViewComponent(DiscoveryClient client) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(SongDto? current, DiscoveryPage? catalog)
    {
        var result = catalog ?? (ViewContext.ViewData["SkipCatalog"] is true
            ? new DiscoveryPage([], 0, 1, 0, null, null, DtoLayer.Catalog.SongSort.Popular, Offline: true)
            : await client.ListAsync(HttpContext.RequestAborted));
        ViewData["Offline"] = result.Offline;
        ViewData["Access"] = result;
        var songs = result.Songs.OrderByDescending(s => s.CanPlay == true).ToList();
        if (current != null)
        {
            songs.RemoveAll(s => s.Id == current.Id);
            songs.Insert(0, current);
        }
        return View(songs);
    }
}
