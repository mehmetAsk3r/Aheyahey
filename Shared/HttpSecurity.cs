using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace Aheyahey.Shared;

internal static class HttpSecurity
{
    internal const string AccountPolicy = "AccountRequests";

    internal static void AddHttpSecurity(this WebApplicationBuilder builder, int permitLimit)
    {
        // Request URLs and framework exception dumps can include user input.
        builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
        builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);
        builder.Logging.AddFilter("Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware", LogLevel.None);
        builder.Services.AddAntiforgery(options =>
        {
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Strict;
        });
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(AccountPolicy, context =>
            {
                var ip = context.Connection.RemoteIpAddress;
                var client = ip?.IsIPv4MappedToIPv6 == true ? ip.MapToIPv4() : ip;
                return RateLimitPartition.GetFixedWindowLimiter(
                    (client?.ToString(), context.GetEndpoint()?.DisplayName),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit, Window = TimeSpan.FromMinutes(1), QueueLimit = 0
                    });
            });
            options.OnRejected = (rejected, _) =>
            {
                var response = rejected.HttpContext.Response;
                if (rejected.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry))
                    response.Headers.RetryAfter = Math.Ceiling(retry.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                response.Headers.CacheControl = "no-store";
                return ValueTask.CompletedTask;
            };
        });
    }

    internal static void UseHttpSecurity(this WebApplication app, bool api = false)
    {
        if (!app.Environment.IsDevelopment()) app.UseHsts();
        app.Use(async (context, next) =>
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers.XContentTypeOptions = "nosniff";
                headers.XFrameOptions = "DENY";
                headers["Referrer-Policy"] = "no-referrer";
                headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
                if (api || context.Response.StatusCode >= 400) headers.CacheControl = "private, no-store";
                // Scalar uses an inline bootstrap script and only exists in Development.
                if (!(api && app.Environment.IsDevelopment() && context.Request.Path.StartsWithSegments("/scalar")))
                    headers.ContentSecurityPolicy = api
                        ? "default-src 'none'; frame-ancestors 'none'; base-uri 'none'"
                        : "default-src 'self'; base-uri 'self'; object-src 'none'; frame-ancestors 'none'; " +
                          "form-action 'self'; script-src 'self'; style-src 'self'; style-src-attr 'unsafe-inline'; " +
                          "img-src 'self' data: blob:; media-src 'self' blob:; connect-src 'self'";
                return Task.CompletedTask;
            });
            await next();
        });
        if (api) app.UseExceptionHandler();
        else app.UseExceptionHandler(error => error.Run(async context =>
        {
            app.Logger.LogError(5001, "Request failed. Trace {TraceId}", context.TraceIdentifier);
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("İşlem tamamlanamadı. Lütfen tekrar deneyin.");
        }));
        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseRateLimiter();
    }
}
