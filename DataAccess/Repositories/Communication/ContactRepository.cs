using BusinessLayer.Repositories.Communication;
using DataAccess.Context;
using DtoLayer.Common;
using DtoLayer.Communication;
using EntityLayer.Entities.Communication;
using EntityLayer.Entities.Management;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Communication;

internal sealed class ContactRepository(AheyaheyContext db) : IContactRepository
{
    public async Task<PageResult<ContactSummary>> ListAsync(bool? handled, int page, CancellationToken ct)
    {
        const int size = 20;
        var query = db.ContactMessages.AsNoTracking();
        if (handled.HasValue) query = query.Where(m => m.HandledAt.HasValue == handled.Value);
        var count = await query.CountAsync(ct);
        var items = await query.OrderBy(m => m.HandledAt.HasValue).ThenByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id).Skip((page - 1) * size).Take(size)
            .Select(m => new ContactSummary(m.Id, m.SenderName, m.Subject, m.CreatedAt, m.HandledById, m.HandledAt))
            .ToListAsync(ct);
        return new(items, count, page, size);
    }

    public Task<ContactDetail?> DetailAsync(long id, CancellationToken ct) =>
        db.ContactMessages.AsNoTracking().Where(m => m.Id == id)
            .Select(m => new ContactDetail(new ContactSummary(m.Id, m.SenderName, m.Subject, m.CreatedAt,
                m.HandledById, m.HandledAt), m.Email, m.Body)).SingleOrDefaultAsync(ct);

    public async Task<HandleResult> HandleAsync(long id, int actor, DateTimeOffset now, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var target = db.ContactMessages.Where(m => m.Id == id);
        var updated = await target.Where(m => m.HandledAt == null && m.HandledById == null)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.HandledById, actor)
                .SetProperty(m => m.HandledAt, now), ct);
        if (updated == 0)
            return await target.AnyAsync(ct) ? HandleResult.AlreadyHandled : HandleResult.Missing;

        db.AuditLogs.Add(new AuditLog
        {
            ActorId = actor, OccurredAt = now, Action = "Contact.Handle",
            ResourceType = nameof(ContactMessage), ResourceId = id.ToString(), Succeeded = true
        });
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return HandleResult.Saved;
    }
}
