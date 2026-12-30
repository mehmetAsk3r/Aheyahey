using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using BusinessLayer.Services.Communication;
using DtoLayer.Common;
using DtoLayer.Communication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Admin;

[ApiController, Authorize(Policy = "AdminOnly"), Route("api/admin/contacts")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ContactsController(ContactService service) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<ContactSummary>> List(CancellationToken ct, bool? handled = null,
        [Range(1, 10000000)] int page = 1) => service.ListAsync(handled, page, ct);

    [HttpGet("{id:long:min(1)}")]
    public async Task<ActionResult<ContactDetail>> Detail(long id, CancellationToken ct) =>
        await service.DetailAsync(id, ct) is { } item ? Ok(item) : NotFound();

    [HttpPut("{id:long:min(1)}/handle")]
    public async Task<IActionResult> Handle(long id, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actor) || actor <= 0) return Forbid();
        if (HttpContext.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpRequestBodyDetectionFeature>()?.CanHaveBody == true)
            return BadRequest();
        return await service.HandleAsync(id, actor, ct) switch
        {
            HandleResult.Saved => NoContent(),
            HandleResult.Missing => NotFound(),
            _ => Conflict()
        };
    }
}
