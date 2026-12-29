using BusinessLayer.Repositories.Media;
using DataAccess.Context;
using DataAccess.Repositories.Common;
using DtoLayer.Media;
using EntityLayer.Entities.Media;
using EntityLayer.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Media;

internal sealed class MediaRepository(AheyaheyContext context) : GenericRepository<MediaAsset>(context), IMediaRepository
{
    public Task<List<MediaItem>> ListAsync(CancellationToken ct) =>
        Query.OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id)
            .Select(m => new MediaItem(m.Id, m.OriginalFileName, m.ContentType, m.FileSize, m.Duration, m.Bitrate, m.CreatedAt,
                m.License == null ? "Lisans eksik" : m.License.ApprovedAt != null ? "Onaylı" :
                m.License.ReviewNote != null ? "Düzeltme gerekli" : "Onay bekliyor"))
            .ToListAsync(ct);

    public Task<List<MediaOption>> OptionsAsync(bool audio, CancellationToken ct) =>
        Query.Where(m => m.MediaType == (audio ? MediaType.Audio : MediaType.Image))
            .OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id)
            .Select(m => new MediaOption(m.Id, m.OriginalFileName)).ToListAsync(ct);

    public Task<bool> IsImageAsync(int id, CancellationToken ct) =>
        Query.AnyAsync(m => m.Id == id && m.MediaType == MediaType.Image, ct);
}
