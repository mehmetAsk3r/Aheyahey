using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Aheyahey.Api.ExceptionHandlers;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title) = exception switch
        {
            DbUpdateConcurrencyException => (409, "Kayıt değişti. Sayfayı yenileyin."),
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 or 547 } }
                => (409, "İşlem mevcut kayıtlarla çakışıyor."),
            BadHttpRequestException bad => (bad.StatusCode, "Geçersiz istek."),
            _ => (500, "İşlem tamamlanamadı.")
        };

        logger.LogError("API error {Status} {Type} {TraceId}", status, exception.GetType().Name, context.TraceIdentifier);
        await Results.Problem(statusCode: status, title: title,
            extensions: new Dictionary<string, object?> { ["traceId"] = context.TraceIdentifier })
            .ExecuteAsync(context);
        return true;
    }
}