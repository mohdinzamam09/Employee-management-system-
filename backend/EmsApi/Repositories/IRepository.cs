using System.Linq.Expressions;

namespace EmsApi.Repositories;

public interface IRepository<T> where T : class
{
    Task<List<T>> FindAsync(Expression<Func<T, bool>>? predicate = null, params Expression<Func<T, object?>>[] includes);
    Task<T?> GetByIdAsync(int id, params Expression<Func<T, object?>>[] includes);
    Task AddAsync(T entity);
    void Remove(T entity);
    /// <summary>Tells EF which Version the client last saw (optimistic concurrency).</summary>
    void SetOriginalVersion(T entity, Guid version);
    Task SaveAsync();
}
