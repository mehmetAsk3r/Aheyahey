using Aheyahey.WebUI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Aheyahey.WebUI.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class HomeController(Aheyahey.WebUI.Services.DiscoveryClient catalog) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct, string? q = null,
            DtoLayer.Subscription.PlanLevel? plan = null, DtoLayer.Catalog.SongSort sort = DtoLayer.Catalog.SongSort.Popular,
            int page = 1, bool fragment = false)
        {
            if (!ModelState.IsValid || q?.Length > 150 || page is < 1 or > 10000000 ||
                !Enum.IsDefined(sort) || (plan.HasValue && !Enum.IsDefined(plan.Value))) return BadRequest();

            var result = await catalog.ListAsync(ct, q?.Trim(), plan, sort, page);
            if (!result.Offline && page > 1 && result.Songs.Count == 0)
                return RedirectToAction(nameof(Index), new { q, plan, sort, fragment });
            return fragment ? PartialView("_Catalog", result) : View(result);
        }

        [HttpGet("/catalog/cover/{id:int:min(1)}")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Cover(int id, CancellationToken ct)
        {
            if (await catalog.CoverAsync(id, ct) is { } cover)
                return File(cover.Bytes, cover.Mime);
            return Redirect("/art/cover.svg");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
