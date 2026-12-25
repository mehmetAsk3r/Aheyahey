using BusinessLayer.Repositories.Subscription;
using DataAccess.Context;
using DtoLayer.Common;
using DtoLayer.Subscription;
using EntityLayer.Entities.Management;
using EntityLayer.Entities.Subscription;
using EntityLayer.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Subscription;

internal sealed class MemberRepository(AheyaheyContext db) : IMemberRepository
{
    private static readonly string[] Plans = Enum.GetNames<PlanLevel>();
    private const string Action = "Subscription.Change";

    private IQueryable<DataAccess.Identity.AppUser> Members(string? q, PlanLevel? plan)
    {
        var users = db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q))
            users = users.Where(u => (u.FirstName + " " + u.LastName).Contains(q) ||
                u.UserName!.Contains(q) || u.Email!.Contains(q));

        if (plan.HasValue)
        {
            var target = plan.Value.ToString();
            var subscriptions = from link in db.UserRoles
                                join role in db.Roles on link.RoleId equals role.Id
                                where Plans.Contains(role.Name!)
                                select new { link.UserId, role.Name };
            users = users.Where(u => subscriptions.Count(r => r.UserId == u.Id) == 1 &&
                subscriptions.Any(r => r.UserId == u.Id && r.Name == target));
        }
        return users;
    }

    private IQueryable<MemberDto> Project(IQueryable<DataAccess.Identity.AppUser> users)
    {
        var roles = from link in db.UserRoles
                    join role in db.Roles on link.RoleId equals role.Id
                    select new { link.UserId, role.Name };
        var subscriptions = roles.Where(r => Plans.Contains(r.Name!));
        return from user in users
               let current = subscriptions.Count(r => r.UserId == user.Id) == 1 ? subscriptions.Where(r => r.UserId == user.Id).Select(r => r.Name).FirstOrDefault() : null
               select new MemberDto(user.Id, user.FirstName + " " + user.LastName, user.Email!,
                   current == "Free" ? PlanLevel.Free : current == "Standard" ? PlanLevel.Standard :
                   current == "Premium" ? PlanLevel.Premium : current == "Diamond" ? PlanLevel.Diamond : null,
                   roles.Where(r => r.UserId == user.Id && !Plans.Contains(r.Name!))
                       .OrderByDescending(r => r.Name == "SuperAdmin").ThenBy(r => r.Name).Select(r => r.Name).FirstOrDefault(),
                   user.CreatedAt, user.IsActive);
    }

    public async Task<PageResult<MemberDto>> SearchAsync(PageRequest pagination, string? q, PlanLevel? plan, CancellationToken ct)
    {
        var query = Members(q, plan);
        var count = await query.CountAsync(ct);
        var rows = await Project(query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
            .Skip((pagination.Page - 1) * pagination.PageSize).Take(pagination.PageSize)).ToListAsync(ct);
        return new(rows, count, pagination.Page, pagination.PageSize);
    }

    public Task<MemberDto?> GetAsync(int id, CancellationToken ct) =>
        Project(Members(null, null).Where(m => m.Id == id)).SingleOrDefaultAsync(ct);

    public async Task<PageResult<PlanEvent>> HistoryAsync(PageRequest pagination, string? q, PlanLevel? plan, CancellationToken ct)
    {
        var query = from h in db.SubscriptionHistories
                    join u in db.Users on h.UserId equals u.Id
                    let actor = (from log in db.AuditLogs
                                 join a in db.Users on log.ActorId equals a.Id
                                 where log.Action == Action && log.ResourceType == nameof(SubscriptionHistory) &&
                                     log.ResourceId == h.Id.ToString() && log.Succeeded
                                 select a.UserName).FirstOrDefault()
                    select new { History = h, u.UserName, u.Email, Name = u.FirstName + " " + u.LastName, Actor = actor };
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(x => x.Name.Contains(q) || x.UserName!.Contains(q) ||
                x.Email!.Contains(q) || x.Actor!.Contains(q));
        if (plan.HasValue)
            query = query.Where(x => x.History.PreviousLevel == (SubscriptionLevel)plan.Value ||
                x.History.NewLevel == (SubscriptionLevel)plan.Value);
        var count = await query.CountAsync(ct);
        var rows = await query.OrderByDescending(x => x.History.ChangedAt).ThenByDescending(x => x.History.Id)
            .Skip((pagination.Page - 1) * pagination.PageSize).Take(pagination.PageSize)
            .Select(x => new PlanEvent(x.UserName!, (PlanLevel)x.History.PreviousLevel,
                (PlanLevel)x.History.NewLevel, x.History.ChangedAt, x.Actor)).ToListAsync(ct);
        return new(rows, count, pagination.Page, pagination.PageSize);
    }

    public async Task<PlanResult> ChangeAsync(int id, int actor, PlanUpdate input, DateTimeOffset now, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        // Serialize plan edits for this account and invalidate stale Identity writes.
        var updated = await db.Users.Where(u => u.Id == id)
            .ExecuteUpdateAsync(set => set.SetProperty(u => u.ConcurrencyStamp, Guid.NewGuid().ToString()), ct);
        if (updated == 0) return PlanResult.Missing;

        var roles = await db.Roles.Where(r => Plans.Contains(r.Name!))
            .Select(r => new { r.Id, r.Name }).ToListAsync(ct);
        var ids = roles.Select(r => r.Id).ToArray();
        var links = await db.UserRoles.Where(r => r.UserId == id && ids.Contains(r.RoleId)).ToListAsync(ct);
        var target = roles.SingleOrDefault(r => r.Name == input.Target.ToString());
        if (target == null || links.Count != 1 ||
            roles.Single(r => r.Id == links[0].RoleId).Name != input.Expected.ToString())
            return PlanResult.Conflict;

        db.UserRoles.Remove(links[0]);
        db.UserRoles.Add(new IdentityUserRole<int> { UserId = id, RoleId = target.Id });
        var history = new SubscriptionHistory
        {
            UserId = id, PreviousLevel = (SubscriptionLevel)input.Expected,
            NewLevel = (SubscriptionLevel)input.Target, ChangedAt = now
        };
        db.SubscriptionHistories.Add(history);
        await db.RefreshTokens.Where(t => t.UserId == id && t.RevokedAt == null)
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.RevokedAt, now), ct);
        await db.SaveChangesAsync(ct);
        db.AuditLogs.Add(new AuditLog
        {
            ActorId = actor, Action = Action, ResourceType = nameof(SubscriptionHistory),
            ResourceId = history.Id.ToString(), Succeeded = true, OccurredAt = now
        });
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return PlanResult.Changed;
    }
}
