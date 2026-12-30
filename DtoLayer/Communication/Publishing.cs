using System.ComponentModel.DataAnnotations;
using DtoLayer.Media;

namespace DtoLayer.Communication;

public sealed record NoticeInput([Required, MaxLength(200)] string Title, [Required, MaxLength(4000)] string Body,
    DateTimeOffset? PublishAt, DateTimeOffset? ExpiresAt);
public sealed record MessageInput([Range(1, int.MaxValue)] int RecipientId, [Required, MaxLength(200)] string Title,
    [Required, MaxLength(4000)] string Body);
public sealed record BannerInput([Range(1, int.MaxValue)] int ImageAssetId, [Required, MaxLength(250)] string AltText,
    [MaxLength(512)] string? TargetPath, [Range(0, 9999)] int DisplayOrder, bool IsActive,
    DateTimeOffset? StartsAt, DateTimeOffset? EndsAt);

public sealed record NoticeRow(int Id, NoticeInput Input, int Delivered, int Read);
public sealed record BannerRow(int Id, BannerInput Input, bool Approved);
public sealed record MessageRow(long Id, int RecipientId, string Title, DateTimeOffset CreatedAt, DateTimeOffset? ReadAt);
public sealed record InboxItem(long Id, int? AnnouncementId, string Title, string Body, DateTimeOffset CreatedAt, DateTimeOffset? ReadAt);
public sealed record PublishingPage(List<NoticeRow> Notices, List<BannerRow> Banners, List<MessageRow> Messages,
    List<MediaOption> Images, int Page, bool HasNext);
