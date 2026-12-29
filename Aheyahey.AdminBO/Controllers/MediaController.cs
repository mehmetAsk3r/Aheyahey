using Aheyahey.AdminBO.Services.Catalog;
using DtoLayer.Media;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

public sealed class MediaController(MediaClient media, ILogger<MediaController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var items = await media.ListAsync(ct);
        if (items == null) ViewData["Error"] = "Medya kütüphanesi alınamadı.";
        return View(items ?? []);
    }

    [HttpGet]
    public async Task<IActionResult> Preview(int id, CancellationToken ct)
    {
        if (id <= 0) return NotFound();
        try
        {
            return await StreamPreviewAsync(id, ct);
        }
        catch (Exception ex) when (ct.IsCancellationRequested &&
            ex is OperationCanceledException or IOException or HttpRequestException or ObjectDisposedException)
        {
            // Seeking or leaving the page can cancel the request during an SSL read.
            logger.LogDebug("Preview {AssetId} canceled by client.", id);
            return new EmptyResult();
        }
        catch (Exception ex) when (ex is IOException or HttpRequestException or OperationCanceledException)
        {
            logger.LogWarning("Preview transfer failed for asset {AssetId} ({Type}).", id, ex.GetType().Name);
            if (!Response.HasStarted)
            {
                Response.Clear();
                return StatusCode(StatusCodes.Status502BadGateway);
            }

            HttpContext.Abort();
            return new EmptyResult();
        }
    }

    private async Task<IActionResult> StreamPreviewAsync(int id, CancellationToken ct)
    {
        using var upstream = await media.SendAsync(HttpMethod.Get, $"/{id}/preview", ct, stream: true);
        Response.Headers.CacheControl = "private, no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        Response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";
        var headers = upstream.Content.Headers;
        if (headers.ContentRange != null) Response.Headers.ContentRange = headers.ContentRange.ToString();
        if (!upstream.IsSuccessStatusCode) return StatusCode((int)upstream.StatusCode);
        Response.StatusCode = (int)upstream.StatusCode;
        Response.ContentType = headers.ContentType?.MediaType;
        Response.ContentLength = headers.ContentLength;
        Response.Headers.AcceptRanges = upstream.Headers.AcceptRanges.ToString();
        await upstream.Content.CopyToAsync(Response.Body, ct);
        return new EmptyResult();
    }

    [HttpPost, RequestSizeLimit(MediaItem.MaxRequest)]
    public async Task<IActionResult> Upload(IFormFile? file, CancellationToken ct)
    {
        if (file is null || !MediaItem.IsValidUpload(file.FileName, file.Length) || Request.Form.Files.Count != 1)
            return BadRequest();
        using var response = await media.UploadAsync(file, ct);
        if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode);
        return Json(await response.Content.ReadFromJsonAsync<MediaItem>(ct));
    }
}
