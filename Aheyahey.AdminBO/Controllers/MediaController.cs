using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

// Dosya seçimi ve biçim/boyut kontrolü tarayıcıda çalışır; yükleme API bağlantısıyla eklenecek.
public sealed class MediaController : Controller
{
    public IActionResult Index() => View();
}
