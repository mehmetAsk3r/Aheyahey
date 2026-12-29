using BusinessLayer.Repositories.Licensing;
using DataAccess.Context;
using EntityLayer.Entities.Licensing;
using EntityLayer.Entities.Management;
using DtoLayer.Licensing;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Licensing;

internal sealed class MusicLicenseRepository(AheyaheyContext context) : IMusicLicenseRepository
{
    public async Task<LicenseInfo?> GetAsync(int assetId, CancellationToken ct)
    {
        var asset = await context.MediaAssets.AsNoTracking().Include(a => a.License)
            .SingleOrDefaultAsync(a => a.Id == assetId, ct);
        if (asset == null) return null;
        var l = asset.License;
        return new(asset.Id, asset.OriginalFileName, l?.WorkTitle, l?.Creator, l?.LicenseName,
            l?.SourceUrl, l?.LicenseUrl, l?.VerifiedAt, l?.ApprovedAt, l?.ReviewNote,
            l == null ? null : Convert.ToBase64String(l.Version));
    }

    public async Task<LicenseResult> SaveAsync(int assetId, int actor, LicenseInput input, CancellationToken ct)
    {
        var asset = await context.MediaAssets.Include(a => a.License).SingleOrDefaultAsync(a => a.Id == assetId, ct);
        if (asset == null) return LicenseResult.Missing;
        var l = asset.License;
        if ((l == null ? null : Convert.ToBase64String(l.Version)) != input.Version) return LicenseResult.Conflict;
        if (l == null)
        {
            l = new MusicLicense { MediaAssetId = assetId, Creator = input.Creator, LicenseName = input.LicenseName,
                SourceUrl = input.SourceUrl, LicenseUrl = input.LicenseUrl };
            context.MusicLicenses.Add(l);
        }
        l.WorkTitle = input.WorkTitle.Trim();
        l.Creator = input.Creator.Trim();
        l.LicenseName = input.LicenseName.Trim();
        l.SourceUrl = input.SourceUrl.Trim();
        l.LicenseUrl = input.LicenseUrl.Trim();
        l.VerifiedAt = DateTimeOffset.UtcNow;
        l.ApprovedAt = null;
        l.ApprovedById = null;
        l.ReviewNote = null;
        return await CommitAsync(assetId, actor, "save", ct);
    }

    public async Task<LicenseResult> DecideAsync(int assetId, int actor, ReviewInput input, CancellationToken ct)
    {
        var l = await context.MusicLicenses.SingleOrDefaultAsync(x => x.MediaAssetId == assetId, ct);
        if (l == null) return LicenseResult.Missing;
        if (Convert.ToBase64String(l.Version) != input.Version ||
            (input.Decision == "withdraw") != l.ApprovedAt.HasValue || l.ReviewNote != null)
            return LicenseResult.Conflict;
        bool approve = input.Decision == "approve";
        l.ApprovedAt = approve ? DateTimeOffset.UtcNow : null;
        l.ApprovedById = approve ? actor : null;
        l.ReviewNote = approve ? null : input.Note!.Trim();
        return await CommitAsync(assetId, actor, input.Decision, ct);
    }

    private async Task<LicenseResult> CommitAsync(int id, int actor, string decision, CancellationToken ct)
    {
        context.AuditLogs.Add(new AuditLog { ActorId = actor, Action = "License." + decision,
            ResourceType = "MediaAsset", ResourceId = id.ToString(), Succeeded = true });
        await context.SaveChangesAsync(ct);
        return LicenseResult.Saved;
    }

    public async Task<IReadOnlyList<MusicLicenseDto>> ListAsync(int songId, CancellationToken cancellationToken) =>
        await context.MusicLicenses.AsNoTracking()
            .Where(x => x.SongId == songId || (x.MediaAssetId != null && context.Songs.Any(s => s.Id == songId && s.AudioAssetId == x.MediaAssetId)))
            .OrderBy(x => x.Id)
            .Select(x => new MusicLicenseDto(x.Id, x.LicenseName, x.Creator, x.VerifiedAt))
            .ToListAsync(cancellationToken);
}
