using System.Linq.Expressions;

namespace Cookbook.Api.Repositories;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<List<TResult>> GetAllAsync<TResult>(Expression<Func<T, TResult>> select,
        Expression<Func<T, bool>>? filter = null);
    Task<bool> AnyAsync(Expression<Func<T, bool>> filter);
    void Add(T entity);
    void Update(T entity);
    void Remove(T entity);
}
