using Aheyahey.AdminBO.Models.Catalog;
using Aheyahey.AdminBO.Services.Identity;
using DtoLayer.Subscription;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

public sealed class HistoryController(MemberClient api) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, PlanLevel? plan, int page = 1)
    {
        if (!ModelState.IsValid || page < 1 || page > int.MaxValue / 100 || q?.Length > 256) return BadRequest();
        var result = await api.ListAsync<PlanEvent>("/history", q, plan, page, HttpContext.RequestAborted);
        if (result == null) ViewData["Error"] = "Liste alınamadı. Lütfen tekrar deneyin.";
        if (result != null && page > 1 && result.Items.Count == 0)
            return RedirectToAction(nameof(Index), new { q, plan });
        ViewData["Page"] = page;
        ViewData["Pages"] = result?.TotalPages ?? 0;
        return View(new ListPage<PlanEvent>(result?.Items ?? [], result?.TotalCount ?? 0, q, plan));
    }
}
