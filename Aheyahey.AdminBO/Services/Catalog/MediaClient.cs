using DtoLayer.Media;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Aheyahey.AdminBO.Services.Catalog;

public sealed class MediaClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
    : CatalogClient<MediaItem>("media", factory, accessor)
{
    public async Task<List<MediaItem>?> ListAsync(CancellationToken ct)
    {
        using var response = await SendAsync(HttpMethod.Get, "", ct);
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<List<MediaItem>>(ct) : null;
    }

    public async Task<List<SelectListItem>?> OptionsAsync(bool audio, CancellationToken ct)
    {
        using var response = await SendAsync(HttpMethod.Get, $"/options?audio={audio}", ct);
        if (!response.IsSuccessStatusCode) return null;
        var items = await response.Content.ReadFromJsonAsync<List<MediaOption>>(ct);
        return items?.Select(x => new SelectListItem($"{x.Name} (#{x.Id})", x.Id.ToString())).ToList();
    }

    public async Task<HttpResponseMessage> UploadAsync(IFormFile file, CancellationToken ct)
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(file.OpenReadStream()), "file", file.FileName);
        return await SendAsync(HttpMethod.Post, "", ct, content: content);
    }
}
