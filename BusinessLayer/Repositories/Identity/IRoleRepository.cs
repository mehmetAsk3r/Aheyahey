using DtoLayer.Identity;

namespace BusinessLayer.Repositories.Identity;

public interface IRoleRepository
{
    Task<IReadOnlyList<RoleDto>> ListAsync(CancellationToken cancellationToken);
}
