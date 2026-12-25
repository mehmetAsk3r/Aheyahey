using DtoLayer.Communication;

namespace BusinessLayer.Repositories.Communication;

public interface IAnnouncementRepository
{
    Task<IReadOnlyList<AnnouncementDto>> ListAsync(DateTimeOffset now, CancellationToken cancellationToken);
}
