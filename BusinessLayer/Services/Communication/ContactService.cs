using BusinessLayer.Repositories.Communication;
using DtoLayer.Common;
using DtoLayer.Communication;

namespace BusinessLayer.Services.Communication;

public sealed class ContactService(IContactRepository repository, TimeProvider clock)
{
    public Task<PageResult<ContactSummary>> ListAsync(bool? handled, int page, CancellationToken ct) =>
        repository.ListAsync(handled, page, ct);

    public Task<ContactDetail?> DetailAsync(long id, CancellationToken ct) => repository.DetailAsync(id, ct);

    public Task<HandleResult> HandleAsync(long id, int actor, CancellationToken ct) =>
        repository.HandleAsync(id, actor, clock.GetUtcNow(), ct);
}
