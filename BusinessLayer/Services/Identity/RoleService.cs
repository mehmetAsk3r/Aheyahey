using BusinessLayer.Repositories.Identity;
using DtoLayer.Identity;

namespace BusinessLayer.Services.Identity;

public sealed class RoleService(IRoleRepository repository) : IRoleService
{
    public Task<IReadOnlyList<RoleDto>> ListAsync(CancellationToken cancellationToken) =>
        repository.ListAsync(cancellationToken);
}
