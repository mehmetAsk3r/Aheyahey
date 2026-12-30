using DtoLayer.Management;

namespace Aheyahey.AdminBO.Services.Catalog;

public sealed class SettingsClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
    : CatalogClient<UpdateSettings>("settings", factory, accessor)
{
    public async Task<T?> GetAsync<T>(string suffix, CancellationToken ct) where T : class
    {
        using var response = await SendAsync(HttpMethod.Get, suffix, ct);
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<T>(ct) : null;
    }
}
