using System.Security.Claims;
using BusinessLayer.Services.Management;
using DtoLayer.Management;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Admin;

[ApiController, Authorize(Policy = "AdminOnly"), Route("api/admin/settings")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SettingsController(SettingsService service) : ControllerBase
{
    [HttpGet]
    public Task<PanelSettings> Get(CancellationToken ct) => service.ReadAsync(ct);

    [HttpPut, Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Update(UpdateSettings input, CancellationToken ct)
    {
        if (!input.IsValid()) return BadRequest();
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actor) || actor <= 0) return Forbid();
        return await service.SaveAsync(input, actor, ct) ? NoContent() : Conflict();
    }

    [HttpGet("history")]
    public async Task<ActionResult<AuditPage>> History(CancellationToken ct, int page = 1, bool? success = null)
    {
        if (page is < 1 or > int.MaxValue / 50) return BadRequest();
        return await service.HistoryAsync(page, success, ct);
    }
}
