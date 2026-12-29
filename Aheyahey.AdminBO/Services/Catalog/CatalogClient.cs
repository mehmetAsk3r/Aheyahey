using System.Net;
using System.Net.Http.Headers;
using Aheyahey.AdminBO.Services.Identity;
using Aheyahey.Shared;
using Microsoft.AspNetCore.Authentication;

namespace Aheyahey.AdminBO.Services.Catalog;

public abstract class CatalogClient<T>(string resource, IHttpClientFactory factory, IHttpContextAccessor accessor) where T : class
{
    public async Task<HttpResponseMessage> SendAsync(HttpMethod method, string suffix, CancellationToken ct,
        T? input = null, HttpContent? content = null, bool stream = false)
    {
        var token = await accessor.HttpContext!.GetTokenAsync(AdminCookieEvents.TokenName);
        if (string.IsNullOrEmpty(token)) return new(HttpStatusCode.Unauthorized);
        using var client = factory.CreateClient(ApiConnection.ClientName);
        using var request = new HttpRequestMessage(method, "api/admin/" + resource + suffix);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Content = content ?? (input == null ? null : JsonContent.Create(input));
        try
        {
            if (stream && RangeHeaderValue.TryParse(accessor.HttpContext!.Request.Headers.Range, out var range))
                request.Headers.Range = range;
            return await client.SendAsync(request, stream ? HttpCompletionOption.ResponseHeadersRead
                : HttpCompletionOption.ResponseContentRead, ct);
        }
        catch (HttpRequestException) { return new(HttpStatusCode.ServiceUnavailable); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return new(HttpStatusCode.GatewayTimeout); }
    }
}
