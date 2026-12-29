using System.Security.Claims;
using BusinessLayer.Services.Licensing;
using DtoLayer.Licensing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Admin;

[ApiController, Authorize(Policy = "AdminOnly"), Route("api/admin/licenses")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class LicensesController(IMusicLicenseService service) : ControllerBase
{
    [HttpGet("{id:int:min(1)}")]
    public async Task<ActionResult<LicenseInfo>> Get(int id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } info ? Ok(info) : NotFound();

    [HttpPut("{id:int:min(1)}")]
    public async Task<IActionResult> Save(int id, LicenseInput input, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int actor)) return Forbid();
        return Result(await service.SaveAsync(id, actor, input, ct));
    }

    [HttpPost("{id:int:min(1)}/review")]
    public async Task<IActionResult> Review(int id, ReviewInput input, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int actor)) return Forbid();
        return Result(await service.DecideAsync(id, actor, input, ct));
    }

    private IActionResult Result(LicenseResult result) => result switch
    {
        LicenseResult.Saved => NoContent(),
        LicenseResult.Missing => NotFound(),
        LicenseResult.Conflict => Conflict(),
        _ => BadRequest()
    };
}
