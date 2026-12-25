using Aheyahey.AdminBO.Models.Catalog;
using Aheyahey.AdminBO.Models.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

// Paket değişikliği geçmişi; örnek veriyle çalışır.
public sealed class HistoryController : Controller
{
    public IActionResult Index(string? q, PlanLevel? plan)
    {
        var items = SampleData.PlanChanges
            .Where(c => SampleData.Matches(q, c.UserName, c.ChangedBy))
            .Where(c => plan is null || c.From == plan || c.To == plan)
            .OrderByDescending(c => c.At)
            .ToList();
        return View(new ListPage<PlanChangeRow>(items, SampleData.PlanChanges.Count, q, plan));
    }
}
