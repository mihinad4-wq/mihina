using System.Linq.Expressions;
using Cookbook.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Api.Repositories;

public class Repository<T>(CookbookContext context) : IRepository<T> where T : class
{
    private readonly DbSet<T> _set = context.Set<T>();

    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

    public Task<List<TResult>> GetAllAsync<TResult>(Expression<Func<T, TResult>> select,
        Expression<Func<T, bool>>? filter = null)
    {
        var query = _set.AsNoTracking();
        if (filter != null)
            query = query.Where(filter);

        return query.OrderBy(x => EF.Property<int>(x, "Id")).Select(select).ToListAsync();
    }

    public Task<bool> AnyAsync(Expression<Func<T, bool>> filter) => _set.AnyAsync(filter);
    public void Add(T entity) => _set.Add(entity);
    public void Update(T entity) => _set.Update(entity);
    public void Remove(T entity) => _set.Remove(entity);
}
