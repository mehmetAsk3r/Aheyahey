using BusinessLayer.Repositories.Common;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Common;

internal class GenericRepository<T>(AheyaheyContext context) : IGenericRepository<T> where T : class
{
    protected AheyaheyContext Context => context;
    private DbSet<T> Entities => context.Set<T>();
    protected IQueryable<T> Query => Entities.AsNoTracking();

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await Query.ToListAsync(cancellationToken);

    public ValueTask<T?> FindAsync(object[] keys, CancellationToken cancellationToken = default) =>
        Entities.FindAsync(keys, cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        Entities.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(object[] keys, Action<T> change, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(change);
        var entity = await FindAsync(keys, cancellationToken);
        if (entity is null)
            return false;

        change(entity);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(object[] keys, CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(keys, cancellationToken);
        if (entity is null)
            return false;

        Entities.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
