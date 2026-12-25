using Aheyahey.AdminBO.Services.Catalog;
using DtoLayer.Management;

namespace Aheyahey.AdminBO.Services.Management;

public sealed class DashboardClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
    : CatalogClient<DashboardDto>("dashboard", factory, accessor)
{
    public async Task<DashboardDto?> GetAsync(CancellationToken ct)
    {
        using var response = await SendAsync(HttpMethod.Get, "", ct);
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<DashboardDto>(ct) : null;
    }
}
