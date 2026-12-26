using BusinessLayer.Repositories.Media;
using DtoLayer.Media;
using EntityLayer.Entities.Media;
using EntityLayer.Enums;

namespace BusinessLayer.Services.Media;

public sealed class MediaService(IMediaRepository repository)
{
    // Bound concurrent decoder work across requests.
    private static readonly SemaphoreSlim Slots = new(2);
    private static readonly string Root = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Aheyahey", "PrivateMedia");

    public Task<List<MediaOption>> OptionsAsync(bool audio, CancellationToken ct) => repository.OptionsAsync(audio, ct);

    public Task<List<MediaItem>> ListAsync(CancellationToken ct) => repository.ListAsync(ct);

    public async Task<MediaItem> UploadAsync(Stream stream, long length, string name, int userId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 255 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            name.Any(char.IsControl) || name.Contains('/') || name.Contains('\\') || name.Contains(':'))
            throw new InvalidDataException("Geçersiz dosya adı.");

        var ext = Path.GetExtension(name).ToLowerInvariant();
        var format = MediaInspector.Format(ext);
        if (length <= 0 || length > (format.Image ? MediaItem.MaxImage : MediaItem.MaxAudio))
            throw new InvalidDataException("Dosya boş veya boyut sınırını aşıyor.");

        if (!Path.IsPathFullyQualified(Root)) throw new IOException("Medya deposu kullanılamıyor.");
        Directory.CreateDirectory(Root);
        var key = Guid.NewGuid().ToString("N") + ext;
        var path = Path.Combine(Root, key);
        await Slots.WaitAsync(ct);
        try
        {
            var target = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
            try
            {
                await using (target)
                {
                    await stream.CopyToAsync(target, ct);
                    if (target.Position != length) throw new InvalidDataException("Eksik dosya.");
                }
                var duration = await MediaInspector.VerifyAsync(path, format, ct);
                var asset = new MediaAsset
                {
                    OriginalFileName = name, StoredFileName = key, StorageKey = key,
                    ContentType = format.Mime, MediaType = format.Image ? MediaType.Image : MediaType.Audio,
                    Duration = duration, FileSize = length, UploadedById = userId,
                    Bitrate = duration.HasValue ? (int)Math.Clamp(length * 8 / duration.Value.TotalSeconds / 1000, 1, int.MaxValue) : null
                };
                await repository.AddAsync(asset, ct);
                return new(asset.Id, name, asset.ContentType, length, duration, asset.Bitrate, asset.CreatedAt);
            }
            catch
            {
                File.Delete(path);
                throw;
            }
        }
        finally { Slots.Release(); }
    }
}
