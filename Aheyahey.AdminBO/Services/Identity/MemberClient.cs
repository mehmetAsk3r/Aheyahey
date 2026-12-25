using Aheyahey.AdminBO.Services.Catalog;
using DtoLayer.Common;
using DtoLayer.Subscription;

namespace Aheyahey.AdminBO.Services.Identity;

public sealed class MemberClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
    : CatalogClient<PlanUpdate>("users", factory, accessor)
{
    public async Task<PageResult<T>?> ListAsync<T>(string path, string? q, PlanLevel? plan, int page, CancellationToken ct)
    {
        var query = $"{path}?q={Uri.EscapeDataString(q ?? "")}&plan={plan}&page={page}";
        using var response = await SendAsync(HttpMethod.Get, query, ct);
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<PageResult<T>>(ct) : null;
    }
}
