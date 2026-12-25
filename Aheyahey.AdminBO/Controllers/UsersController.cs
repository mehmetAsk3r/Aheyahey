using Aheyahey.AdminBO.Models.Catalog;
using Aheyahey.AdminBO.Services.Identity;
using DtoLayer.Subscription;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

public sealed class UsersController(MemberClient api) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, PlanLevel? plan, int page = 1)
    {
        if (!ModelState.IsValid || page < 1 || page > int.MaxValue / 100 || q?.Length > 256) return BadRequest();
        var result = await api.ListAsync<MemberDto>("", q, plan, page, HttpContext.RequestAborted);
        if (result == null) ViewData["Error"] = "Liste alınamadı. Lütfen tekrar deneyin.";
        if (result != null && page > 1 && result.Items.Count == 0)
            return RedirectToAction(nameof(Index), new { q, plan });
        ViewData["Page"] = page;
        ViewData["Pages"] = result?.TotalPages ?? 0;
        return View(new ListPage<MemberDto>(result?.Items ?? [], result?.TotalCount ?? 0, q, plan));
    }

    [HttpGet]
    public async Task<IActionResult> ChangePlan(int id, CancellationToken ct)
    {
        using var response = await api.SendAsync(HttpMethod.Get, $"/{id}", ct);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return NotFound();
        if (!response.IsSuccessStatusCode) return Failure("Kullanıcı alınamadı.");
        var user = (await response.Content.ReadFromJsonAsync<MemberDto>(ct))!;
        if (user.Plan is not PlanLevel plan) return Failure("Hesabın tek bir geçerli aboneliği yok.");
        return View(new ChangePlanPage(user, plan));
    }

    [HttpPost]
    public async Task<IActionResult> ChangePlan([FromRoute] int id, PlanLevel expected, PlanLevel target, CancellationToken ct)
    {
        if (!ModelState.IsValid || !Enum.IsDefined(expected) || !Enum.IsDefined(target) || expected == target)
            return Failure("Mevcut paketten farklı bir paket seçin.");

        using var response = await api.SendAsync(HttpMethod.Put, $"/{id}/plan", ct, new(expected, target));
        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            return Failure("Paket bilgisi değişti. Güncel paketi kontrol edin.");
        if (!response.IsSuccessStatusCode) return Failure("Değişiklik doğrulanamadı. Geçmişi kontrol edin.");
        TempData["Notice"] = $"Paket değiştirildi ({expected} → {target}). Kullanıcı yeniden giriş yapmalı.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Failure(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Index));
    }
}
