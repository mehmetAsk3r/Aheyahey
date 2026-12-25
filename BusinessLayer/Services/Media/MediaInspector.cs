using System.Diagnostics;
using System.Globalization;
using System.Text.Json;

namespace BusinessLayer.Services.Media;

internal sealed record MediaFormat(string Demuxer, string Codec, string Mime, bool Image = false);

internal static class MediaInspector
{
    public static MediaFormat Format(string ext) => ext switch
    {
        ".mp3" => new("mp3", "mp3", "audio/mpeg"),
        ".flac" => new("flac", "flac", "audio/flac"),
        ".aac" => new("aac", "aac", "audio/aac"),
        ".m4a" => new("mov", "aac", "audio/mp4"),
        ".jpg" or ".jpeg" => new("jpeg_pipe", "mjpeg", "image/jpeg", true),
        ".png" => new("png_pipe", "png", "image/png", true),
        ".webp" => new("webp_pipe", "webp", "image/webp", true),
        _ => throw Invalid()
    };

    private static InvalidDataException Invalid() => new("Dosya biçimi veya içeriği geçersiz.");

    public static async Task<TimeSpan?> VerifyAsync(string path, MediaFormat format, CancellationToken ct)
    {
        var header = new byte[12];
        await using (var file = File.OpenRead(path))
        {
            if (await file.ReadAtLeastAsync(header, header.Length, false, ct) < header.Length ||
                !MatchesHeader(header, format.Demuxer)) throw Invalid();
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));
        string[] input = ["-protocol_whitelist", "file", "-f", format.Demuxer, "-threads", "1",
            "-max_pixels", "25000000", "-i", path];
        try
        {
            var json = await Run("ffprobe", ["-show_entries", "stream=codec_name,codec_type,width,height:format=duration",
                "-of", "json", .. input], timeout.Token);
            using var doc = JsonDocument.Parse(json);
            var streams = doc.RootElement.GetProperty("streams");
            if (streams.GetArrayLength() != 1 || streams[0].GetProperty("codec_name").GetString() != format.Codec)
                throw Invalid();

            TimeSpan? duration = null;
            if (format.Image)
            {
                long pixels = (long)streams[0].GetProperty("width").GetInt32() * streams[0].GetProperty("height").GetInt32();
                if (pixels is <= 0 or > 25000000) throw Invalid();
            }
            else
            {
                if (!double.TryParse(doc.RootElement.GetProperty("format").GetProperty("duration").GetString(),
                    NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) ||
                    !double.IsFinite(seconds) || seconds is < 0.001 or >= 86400) throw Invalid();
                duration = TimeSpan.FromSeconds(seconds);
            }

            // Decode the entire stream, without publishing or transcoding the original.
            await Run("ffmpeg", ["-nostdin", "-abort_on", "empty_output", "-xerror", "-err_detect", "explode", .. input,
                "-map", "0:0", "-f", "null", "-"], timeout.Token);
            return duration;
        }
        catch (KeyNotFoundException) { throw Invalid(); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { throw Invalid(); }
    }

    private static bool MatchesHeader(ReadOnlySpan<byte> bytes, string demuxer) => demuxer switch
    {
        "png_pipe" => bytes.StartsWith((ReadOnlySpan<byte>)[137, 80, 78, 71, 13, 10, 26, 10]),
        "jpeg_pipe" => bytes.StartsWith((ReadOnlySpan<byte>)[255, 216, 255]),
        "webp_pipe" => bytes.StartsWith("RIFF"u8) && bytes[8..].StartsWith("WEBP"u8),
        "flac" => bytes.StartsWith("fLaC"u8),
        "mov" => bytes[4..].StartsWith("ftyp"u8),
        "mp3" or "aac" => bytes.StartsWith("ID3"u8) || (bytes[0] == 255 && (bytes[1] & 224) == 224),
        _ => false
    };

    private static async Task<string> Run(string tool, string[] arguments, CancellationToken ct)
    {
        var start = new ProcessStartInfo(tool)
        {
            UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true
        };
        start.Environment.Clear();
        foreach (var arg in new[] { "-v", "error", "-max_alloc", "134217728" }.Concat(arguments))
            start.ArgumentList.Add(arg);
        using var process = Process.Start(start) ?? throw new IOException();
        using var cancel = ct.Register(() => { try { process.Kill(); } catch (InvalidOperationException) { } });
        var stdout = process.StandardOutput.ReadToEndAsync(ct);
        var stderr = process.StandardError.BaseStream.CopyToAsync(Stream.Null, ct);
        await process.WaitForExitAsync(ct);
        await stderr;
        var result = await stdout;
        if (process.ExitCode != 0) throw Invalid();
        return result;
    }
}
