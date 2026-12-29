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

    public async Task<(string Path, string Mime)?> PreviewAsync(int id, CancellationToken ct)
    {
        var asset = await repository.FindAsync([id], ct);
        if (asset is null || !Path.IsPathFullyQualified(Root)) return null;
        var key = asset.StorageKey;
        if (!System.Text.RegularExpressions.Regex.IsMatch(key, @"\A[a-f0-9]{32}\.(mp3|flac|aac|m4a|jpg|jpeg|png|webp)\z")) return null;
        var format = MediaInspector.Format(Path.GetExtension(key));
        if (asset.MediaType != (format.Image ? MediaType.Image : MediaType.Audio)) return null;
        var mime = format.Mime;
        var file = new FileInfo(Path.Combine(Root, key));
        if (mime != asset.ContentType || !file.Exists || file.LinkTarget != null || file.Length != asset.FileSize) return null;
        return (file.FullName, mime);
    }

    public Task<List<MediaOption>> OptionsAsync(bool audio, CancellationToken ct) => repository.OptionsAsync(audio, ct);

    public Task<List<MediaItem>> ListAsync(CancellationToken ct) => repository.ListAsync(ct);

    public async Task<MediaItem> UploadAsync(Stream stream, long length, string name, int userId, CancellationToken ct)
    {
        if (!MediaItem.IsValidUpload(name, length))
            throw new InvalidDataException("Dosya adı, biçimi veya boyutu geçersiz.");

        var ext = Path.GetExtension(name).ToLowerInvariant();
        var format = MediaInspector.Format(ext);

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
