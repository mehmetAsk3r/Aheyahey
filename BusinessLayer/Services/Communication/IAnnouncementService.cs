using DtoLayer.Communication;

namespace BusinessLayer.Services.Communication;

public interface IAnnouncementService
{
    Task<IReadOnlyList<AnnouncementDto>> ListAsync(CancellationToken cancellationToken);
}
