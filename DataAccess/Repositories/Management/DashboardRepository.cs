using BusinessLayer.Repositories.Management;
using DataAccess.Context;
using DtoLayer.Management;
using DtoLayer.Subscription;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Management;

internal sealed class DashboardRepository(AheyaheyContext db, ISettingsRepository settings) : IDashboardRepository
{
    public async Task<DashboardDto> ReadAsync(DateTimeOffset now, CancellationToken ct)
    {
        var names = Enum.GetNames<PlanLevel>();
        var subscriptions = from link in db.UserRoles
                            join role in db.Roles on link.RoleId equals role.Id
                            where names.Contains(role.Name!)
                            select new { link.UserId, role.Name };
        var counts = await subscriptions
            .Where(s => !subscriptions.Any(other => other.UserId == s.UserId && other.Name != s.Name))
            .GroupBy(s => s.Name).Select(g => new { Name = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Name!, x => x.Count, ct);
        var plans = Enum.GetValues<PlanLevel>()
            .Select(p => new PackageCount(p, counts.GetValueOrDefault(p.ToString()))).ToList();

        var local = now.ToOffset(TimeSpan.FromHours(3));
        var start = new DateTimeOffset(local.Date.AddDays(-6), local.Offset);
        var plays = await db.ListeningHistories.Where(h => h.ListenedAt >= start && h.ListenedAt <= now)
            .GroupBy(h => EF.Functions.DateDiffSecond(start, h.ListenedAt) / 86400)
            .Select(g => new { Day = g.Key, Count = g.LongCount() })
            .ToDictionaryAsync(x => x.Day, x => x.Count, ct);
        var week = Enumerable.Range(0, 7).Select(i => start.Date.AddDays(i))
            .Select(day => new DailyPlays(DateOnly.FromDateTime(day), plays.GetValueOrDefault((day - start.Date).Days))).ToList();

        var top = await db.Songs.Where(s => s.PlayCount > 0)
            .OrderByDescending(s => s.PlayCount).ThenBy(s => s.Id).Take(5)
            .Select(s => new PopularSong(s.Id, s.Title, s.Album.Artist.Name, s.Album.Title,
                s.PlayCount, (PlanLevel)s.RequiredLevel)).ToListAsync(ct);
        var users = await db.Users.OrderByDescending(u => u.CreatedAt).ThenByDescending(u => u.Id).Take(5)
            .Select(u => new DashboardActivity(u.FirstName + " " + u.LastName, u.CreatedAt)).ToListAsync(ct);
        var uploads = await db.MediaAssets.OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id).Take(5)
            .Select(m => new DashboardActivity(m.OriginalFileName, m.CreatedAt)).ToListAsync(ct);
        var recent = (await settings.ReadAsync(ct)).RecentCount;
        var logs = await (from log in db.AuditLogs
                          join actor in db.Users on log.ActorId equals actor.Id into actors
                          from actor in actors.DefaultIfEmpty()
                          orderby log.OccurredAt descending, log.Id descending
                          select new { log.Action, log.OccurredAt, log.Succeeded, actor.UserName })
                          .Take(recent).ToListAsync(ct);
        var actions = logs.Select(x => new DashboardActivity(
            (x.UserName ?? "Sistem") + " · " + SettingsRepository.Label(x.Action)
            + (x.Succeeded ? "" : " (başarısız)"), x.OccurredAt)).ToList();

        return new(now, await db.Users.CountAsync(ct), await db.Artists.CountAsync(ct),
            await db.Albums.CountAsync(ct), await db.Songs.CountAsync(ct), plans, week, top, users, uploads, actions);
    }
}
