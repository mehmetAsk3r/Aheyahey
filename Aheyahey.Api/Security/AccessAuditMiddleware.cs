using System.Security.Claims;
using DataAccess.Context;
using EntityLayer.Entities.Management;

namespace Aheyahey.Api.Security;

internal sealed class AccessAuditMiddleware(RequestDelegate next, ILogger<AccessAuditMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context, IServiceScopeFactory scopes)
    {
        await next(context);
        var status = context.Response.StatusCode;
        if (status is not (401 or 403)) return;

        // Never log URLs, request bodies, raw credentials or submitted account names.
        logger.LogWarning(4103, "Access denied {Status} {TraceId}", status, context.TraceIdentifier);
        if (status != 403 || !int.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            return;

        // Avoid committing any changes tracked by the denied request.
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AheyaheyContext>();
            db.AuditLogs.Add(new AuditLog
            {
                ActorId = id, Action = "Security.AccessDenied", Succeeded = false,
                ResourceType = context.GetRouteValue("controller")?.ToString() ?? "Endpoint",
                ResourceId = context.TraceIdentifier
            });
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(4104, "Access audit failed {Type} {TraceId}", ex.GetType().Name, context.TraceIdentifier);
        }
    }
}
