using BusinessLayer.Repositories.Subscription;
using DtoLayer.Common;
using DtoLayer.Subscription;

namespace BusinessLayer.Services.Subscription;

public sealed class MemberService(IMemberRepository repository, TimeProvider clock)
{
    public Task<PageResult<MemberDto>> SearchAsync(PageRequest pagination, string? q, PlanLevel? plan, CancellationToken ct) =>
        repository.SearchAsync(pagination, q?.Trim(), plan, ct);

    public Task<MemberDto?> GetAsync(int id, CancellationToken ct) => repository.GetAsync(id, ct);

    public Task<PageResult<PlanEvent>> HistoryAsync(PageRequest pagination, string? q, PlanLevel? plan, CancellationToken ct) =>
        repository.HistoryAsync(pagination, q?.Trim(), plan, ct);

    public Task<PlanResult> ChangeAsync(int id, int actor, PlanUpdate input, CancellationToken ct) =>
        !Enum.IsDefined(input.Expected) || !Enum.IsDefined(input.Target) || input.Expected == input.Target
            ? Task.FromResult(PlanResult.Invalid)
            : repository.ChangeAsync(id, actor, input, clock.GetUtcNow(), ct);
}
