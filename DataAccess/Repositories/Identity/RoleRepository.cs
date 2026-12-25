using BusinessLayer.Repositories.Identity;
using DataAccess.Context;
using DtoLayer.Identity;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Identity;

internal sealed class RoleRepository(AheyaheyContext context) : IRoleRepository
{
    public async Task<IReadOnlyList<RoleDto>> ListAsync(CancellationToken cancellationToken) =>
        await context.Roles.AsNoTracking()
            .Where(x => x.Name != null)
            .OrderBy(x => x.Name)
            .Select(x => new RoleDto(x.Id, x.Name!))
            .ToListAsync(cancellationToken);
}
