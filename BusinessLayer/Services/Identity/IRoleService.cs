using DtoLayer.Identity;

namespace BusinessLayer.Services.Identity;

public interface IRoleService
{
    Task<IReadOnlyList<RoleDto>> ListAsync(CancellationToken cancellationToken);
}
