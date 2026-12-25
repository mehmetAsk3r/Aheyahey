using Aheyahey.AdminBO.Models.Catalog;
using Aheyahey.AdminBO.Models.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

// Örnek veriyle çalışır; paket değişikliğini kaydetme (POST) API bağlantısıyla eklenecek.
public sealed class UsersController : Controller
{
    public IActionResult Index(string? q, PlanLevel? plan)
    {
        var items = SampleData.Users
            .Where(u => SampleData.Matches(q, u.FullName, u.Email))
            .Where(u => plan is null || u.Plan == plan)
            .ToList();
        return View(new ListPage<UserRow>(items, SampleData.Users.Count, q, plan));
    }

    public IActionResult ChangePlan(int id, PlanLevel? target)
    {
        var user = SampleData.Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();
        return View(new ChangePlanPage(user, target ?? user.Plan));
    }
}
