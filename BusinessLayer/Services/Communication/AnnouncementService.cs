using BusinessLayer.Repositories.Communication;
using DtoLayer.Communication;

namespace BusinessLayer.Services.Communication;

public sealed class AnnouncementService(IAnnouncementRepository repository, TimeProvider clock) : IAnnouncementService
{
    public Task<IReadOnlyList<AnnouncementDto>> ListAsync(CancellationToken cancellationToken) =>
        repository.ListAsync(clock.GetUtcNow(), cancellationToken);
}
