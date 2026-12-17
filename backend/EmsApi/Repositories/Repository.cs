using System.Linq.Expressions;
using EmsApi.Data;
using Microsoft.EntityFrameworkCore;

namespace EmsApi.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _db;
    public Repository(AppDbContext db) => _db = db;

    private IQueryable<T> WithIncludes(Expression<Func<T, object?>>[] includes)
    {
        IQueryable<T> q = _db.Set<T>();
        foreach (var include in includes) q = q.Include(include);
        return q;
    }

    public async Task<List<T>> FindAsync(Expression<Func<T, bool>>? predicate = null, params Expression<Func<T, object?>>[] includes)
    {
        var q = WithIncludes(includes);
        if (predicate != null) q = q.Where(predicate);
        return await q.ToListAsync();
    }

    public Task<T?> GetByIdAsync(int id, params Expression<Func<T, object?>>[] includes) =>
        WithIncludes(includes).FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);

    public async Task AddAsync(T entity) => await _db.Set<T>().AddAsync(entity);

    public void Remove(T entity) => _db.Set<T>().Remove(entity);

    public void SetOriginalVersion(T entity, Guid version) =>
        _db.Entry(entity).Property("Version").OriginalValue = version;

    public Task SaveAsync() => _db.SaveChangesAsync();
}
