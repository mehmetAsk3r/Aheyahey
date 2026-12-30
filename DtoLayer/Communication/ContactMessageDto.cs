namespace DtoLayer.Communication;

public sealed record ContactSummary(long Id, string SenderName, string Subject, DateTimeOffset CreatedAt,
    int? HandledById, DateTimeOffset? HandledAt);

public sealed record ContactDetail(ContactSummary Message, string Email, string Body);

public enum HandleResult { Saved, Missing, AlreadyHandled }
