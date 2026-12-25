using System.Security.Claims;
using BusinessLayer.Repositories.Subscription;
using BusinessLayer.Services.Subscription;
using DtoLayer.Common;
using DtoLayer.Subscription;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Admin;

[ApiController, Authorize(Policy = "AdminOnly"), Route("api/admin/users")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class UsersController(MemberService service) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<MemberDto>> List([FromQuery] PageRequest pagination, string? q, PlanLevel? plan,
        CancellationToken ct) => service.SearchAsync(pagination, q, plan, ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MemberDto>> Get(int id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } member ? Ok(member) : NotFound();

    [HttpGet("history")]
    public Task<PageResult<PlanEvent>> History([FromQuery] PageRequest pagination, string? q, PlanLevel? plan,
        CancellationToken ct) => service.HistoryAsync(pagination, q, plan, ct);

    [HttpPut("{id:int}/plan")]
    public async Task<IActionResult> Change(int id, PlanUpdate input, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actor)) return Forbid();
        return await service.ChangeAsync(id, actor, input, ct) switch
        {
            PlanResult.Changed => NoContent(),
            PlanResult.Missing => NotFound(),
            PlanResult.Invalid => BadRequest(),
            _ => Conflict()
        };
    }
}
