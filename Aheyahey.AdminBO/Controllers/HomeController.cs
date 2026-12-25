using Aheyahey.AdminBO.Models;
using Aheyahey.AdminBO.Models.Dashboard;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Aheyahey.AdminBO.Controllers
{
    public class HomeController : Controller
    {
        private readonly TimeProvider _clock;

        public HomeController(TimeProvider clock)
        {
            _clock = clock;
        }

        // Örnek veri; AHE-059 istatistik ucu gelince API'den doldurulacak.
        public IActionResult Index()
        {
            return View(DashboardViewModel.Sample(_clock.GetUtcNow()));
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
