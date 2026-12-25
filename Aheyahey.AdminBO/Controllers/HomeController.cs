using Aheyahey.AdminBO.Models;
using Aheyahey.AdminBO.Models.Dashboard;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Aheyahey.AdminBO.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> Statistics([FromServices] Services.Management.DashboardClient api, CancellationToken ct)
        {
            var data = await api.GetAsync(ct);
            if (data == null) return StatusCode(503);
            return PartialView("_Statistics", new DashboardViewModel(data));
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
