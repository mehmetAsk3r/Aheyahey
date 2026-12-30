using DtoLayer.Common;
using DtoLayer.Communication;

namespace BusinessLayer.Repositories.Communication;

public interface IContactRepository
{
    Task<PageResult<ContactSummary>> ListAsync(bool? handled, int page, CancellationToken ct);
    Task<ContactDetail?> DetailAsync(long id, CancellationToken ct);
    Task<HandleResult> HandleAsync(long id, int actor, DateTimeOffset now, CancellationToken ct);
}
