using Aheyahey.Shared;
using Aheyahey.WebUI.Models;
using DtoLayer.Catalog;
using DtoLayer.Subscription;

namespace Aheyahey.WebUI.Services;

public sealed class DiscoveryClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
{
    public async Task<DiscoveryPage> ListAsync(CancellationToken ct, string? q = null, PlanLevel? plan = null,
        SongSort sort = SongSort.Popular, int page = 1)
    {
        using var client = factory.CreateClient(ApiConnection.ClientName);
        client.Timeout = TimeSpan.FromSeconds(4);
        ListenerCookie.Attach(client, accessor.HttpContext);
        var path = $"api/songs?page={page}&pageSize=50&sort={sort}";
        if (plan.HasValue) path += $"&plan={plan}";
        if (!string.IsNullOrEmpty(q)) path += "&q=" + Uri.EscapeDataString(q);
        try
        {
            using var response = await client.GetAsync(path, ct);
            response.EnsureSuccessStatusCode();
            var items = await response.Content.ReadFromJsonAsync<List<SongDto>>(ct) ?? throw new System.Text.Json.JsonException();
            int Header(string key) => response.Headers.TryGetValues(key, out var values) &&
                int.TryParse(values.FirstOrDefault(), out var number) ? number : 0;
            var authenticated = Header("X-Listener-Authenticated") == 1;
            return new(items, Header("X-Total-Count"), page, Header("X-Total-Pages"), q, plan, sort,
                Authenticated: authenticated);
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException ||
                                   ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            return new([], 0, page, 0, q, plan, sort, true);
        }
    }

    public async Task<(byte[] Bytes, string Mime)?> CoverAsync(int albumId, CancellationToken ct)
    {
        using var client = factory.CreateClient(ApiConnection.ClientName);
        client.Timeout = TimeSpan.FromSeconds(6);
        client.MaxResponseContentBufferSize = DtoLayer.Media.MediaItem.MaxImage;
        try
        {
            using var result = await client.GetAsync($"api/albums/{albumId}/cover", ct);
            var mime = result.Content.Headers.ContentType?.MediaType;
            if (result.IsSuccessStatusCode && mime is "image/jpeg" or "image/png" or "image/webp")
                return (await result.Content.ReadAsByteArrayAsync(ct), mime);
        }
        catch (Exception ex) when (ex is HttpRequestException || ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            // A missing or withdrawn cover must never fall back to a private media URL.
        }
        return null;
    }
}

