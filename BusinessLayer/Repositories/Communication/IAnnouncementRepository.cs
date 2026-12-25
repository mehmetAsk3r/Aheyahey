using BusinessLayer.Repositories.Common;
using DtoLayer.Communication;
using EntityLayer.Entities.Communication;

namespace BusinessLayer.Repositories.Communication;

public interface IAnnouncementRepository : IGenericRepository<Announcement>
{
    Task<IReadOnlyList<AnnouncementDto>> ListAsync(DateTimeOffset now, CancellationToken cancellationToken);
}
