using BusinessLayer.Repositories.Communication;
using DataAccess.Context;
using DtoLayer.Communication;
using DtoLayer.Media;
using EntityLayer.Entities.Communication;
using EntityLayer.Entities.Management;
using EntityLayer.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Communication;

internal sealed class PublishingRepository(AheyaheyContext db) : IPublishingRepository
{
    private IQueryable<EntityLayer.Entities.Media.MediaAsset> Images => db.MediaAssets.Where(m =>
        m.MediaType == MediaType.Image && m.License != null && m.License.ApprovedAt != null && m.License.ApprovedById != null);

    public async Task<PublishingPage> PageAsync(int page, CancellationToken ct)
    {
        var skip = (page - 1) * 20;
        var notices = await db.Announcements.OrderByDescending(a => a.Id).Skip(skip).Take(21)
            .Select(a => new NoticeRow(a.Id, new NoticeInput(a.Title, a.Body, a.PublishAt, a.ExpiresAt),
                a.Notifications.Count, a.Notifications.Count(n => n.ReadAt != null))).ToListAsync(ct);
        var banners = await db.Banners.OrderBy(b => b.DisplayOrder).ThenBy(b => b.Id).Skip(skip).Take(21)
            .Select(b => new BannerRow(b.Id, new BannerInput(b.ImageAssetId ?? 0, b.AltText, b.TargetPath,
                b.DisplayOrder, b.IsActive, b.StartsAt, b.EndsAt), Images.Any(m => m.Id == b.ImageAssetId))).ToListAsync(ct);
        var messages = await db.Notifications.Where(n => n.AnnouncementId == null).OrderByDescending(n => n.Id)
            .Skip(skip).Take(21).Select(n => new MessageRow(n.Id, n.RecipientId, n.Title, n.CreatedAt, n.ReadAt)).ToListAsync(ct);
        var images = await Images.OrderBy(m => m.OriginalFileName).Select(m => new MediaOption(m.Id, m.OriginalFileName)).ToListAsync(ct);
        return new(notices.Take(20).ToList(), banners.Take(20).ToList(), messages.Take(20).ToList(), images, page,
            notices.Count > 20 || banners.Count > 20 || messages.Count > 20);
    }

    private void Audit(int actor, string action, string type) =>
        db.AuditLogs.Add(new AuditLog { ActorId = actor, Action = action, ResourceType = type, Succeeded = true });

    public async Task<int?> NoticeAsync(int id, NoticeInput input, int actor, CancellationToken ct)
    {
        var a = id == 0 ? new Announcement { Title = input.Title, Body = input.Body, CreatedById = actor }
            : await db.Announcements.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (a == null) return null;
        if (id == 0) db.Announcements.Add(a);
        a.Title = input.Title;
        a.Body = input.Body;
        a.PublishAt = input.PublishAt;
        a.ExpiresAt = input.ExpiresAt;
        Audit(actor, "Announcement.Save", nameof(Announcement));
        await db.SaveChangesAsync(ct);
        return a.Id;
    }

    public async Task<int?> BannerAsync(int id, BannerInput input, int actor, CancellationToken ct)
    {
        var b = id == 0 ? new Banner { AltText = input.AltText, ImageUrl = "", CreatedById = actor }
            : await db.Banners.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (b == null) return null;
        if ((input.IsActive || b.ImageAssetId != input.ImageAssetId) && !await Images.AnyAsync(m => m.Id == input.ImageAssetId, ct))
            return 0;
        if (id == 0) db.Banners.Add(b);
        b.ImageAssetId = input.ImageAssetId;
        b.ImageUrl = $"/api/banners/{input.ImageAssetId}/image";
        b.AltText = input.AltText;
        b.TargetPath = input.TargetPath;
        b.DisplayOrder = input.DisplayOrder;
        b.IsActive = input.IsActive;
        b.StartsAt = input.StartsAt;
        b.EndsAt = input.EndsAt;
        Audit(actor, "Banner.Save", nameof(Banner));
        await db.SaveChangesAsync(ct);
        return b.Id;
    }

    public async Task<long?> SendAsync(MessageInput input, int actor, CancellationToken ct)
    {
        if (!await db.Users.AnyAsync(u => u.Id == input.RecipientId, ct)) return null;
        var n = new Notification { Title = input.Title, Body = input.Body, RecipientId = input.RecipientId };
        db.Notifications.Add(n);
        Audit(actor, "Notification.Send", nameof(Notification));
        await db.SaveChangesAsync(ct);
        return n.Id;
    }

    private IQueryable<Notification> Visible(int user, DateTimeOffset now) => db.Notifications.Where(n =>
        n.RecipientId == user && (n.AnnouncementId == null || (n.Announcement!.PublishAt <= now &&
            (n.Announcement.ExpiresAt == null || n.Announcement.ExpiresAt > now))));

    public async Task<List<InboxItem>> InboxAsync(int user, int page, DateTimeOffset now, CancellationToken ct)
    {
        // Serialize delivery for this recipient across API instances. The unique index is the final guard.
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var resource = $"Inbox:{user}";
        await db.Database.ExecuteSqlInterpolatedAsync($@"
            DECLARE @result int;
            EXEC @result = sys.sp_getapplock @Resource={resource}, @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=5000;
            IF @result < 0 THROW 51000, 'Inbox busy', 1;
            INSERT INTO Notifications (RecipientId, AnnouncementId, Title, Body, CreatedAt)
            SELECT {user}, a.Id, a.Title, a.Body, {now} FROM Announcements a
            WHERE a.PublishAt <= {now} AND (a.ExpiresAt IS NULL OR a.ExpiresAt > {now})
            AND NOT EXISTS (SELECT 1 FROM Notifications n WHERE n.AnnouncementId=a.Id AND n.RecipientId={user});", ct);
        await tx.CommitAsync(ct);
        return await Visible(user, now).OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id)
            .Skip((page - 1) * 20).Take(20)
            .Select(n => new InboxItem(n.Id, n.AnnouncementId,
                n.AnnouncementId == null ? n.Title : n.Announcement!.Title,
                n.AnnouncementId == null ? n.Body : n.Announcement!.Body, n.CreatedAt, n.ReadAt)).ToListAsync(ct);
    }

    public async Task<bool> ReadAsync(int user, long id, DateTimeOffset now, CancellationToken ct)
    {
        var target = Visible(user, now).Where(n => n.Id == id);
        return await target.Where(n => n.ReadAt == null).ExecuteUpdateAsync(s => s.SetProperty(n => n.ReadAt, now), ct) == 1
            || await target.AnyAsync(n => n.ReadAt != null, ct);
    }

    public Task<int?> ImageAsync(int id, DateTimeOffset now, CancellationToken ct) =>
        db.Banners.Visible(now).Where(b => b.ImageAssetId == id).Select(b => b.ImageAssetId).FirstOrDefaultAsync(ct);
}

internal static class BannerQuery
{
    public static IQueryable<Banner> Visible(this IQueryable<Banner> query, DateTimeOffset now) =>
        query.Where(b => b.IsActive && (b.StartsAt == null || b.StartsAt <= now) && (b.EndsAt == null || b.EndsAt > now)
            && b.ImageAsset != null && b.ImageAsset.MediaType == MediaType.Image && b.ImageAsset.License != null
            && b.ImageAsset.License.ApprovedAt != null && b.ImageAsset.License.ApprovedById != null);
}
