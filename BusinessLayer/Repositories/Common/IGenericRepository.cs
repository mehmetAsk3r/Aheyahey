namespace BusinessLayer.Repositories.Common;

public interface IGenericRepository<T> where T : class
{
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    // Supply composite keys in the order configured by HasKey.
    ValueTask<T?> FindAsync(object[] keys, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(object[] keys, Action<T> change, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(object[] keys, CancellationToken cancellationToken = default);
}
