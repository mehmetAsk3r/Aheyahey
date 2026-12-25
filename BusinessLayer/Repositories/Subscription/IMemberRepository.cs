using DtoLayer.Common;
using DtoLayer.Subscription;

namespace BusinessLayer.Repositories.Subscription;

public enum PlanResult { Changed, Missing, Conflict, Invalid }

public interface IMemberRepository
{
    Task<PageResult<MemberDto>> SearchAsync(PageRequest pagination, string? q, PlanLevel? plan, CancellationToken ct);
    Task<MemberDto?> GetAsync(int id, CancellationToken ct);
    Task<PageResult<PlanEvent>> HistoryAsync(PageRequest pagination, string? q, PlanLevel? plan, CancellationToken ct);
    Task<PlanResult> ChangeAsync(int id, int actor, PlanUpdate input, DateTimeOffset now, CancellationToken ct);
}
