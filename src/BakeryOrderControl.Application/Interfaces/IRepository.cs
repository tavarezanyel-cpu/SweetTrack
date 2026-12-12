using System.Linq.Expressions;

namespace BakeryOrderControl.Application.Interfaces;

/// <summary>Persistence contract. The Application layer only knows this interface, never EF Core.</summary>
public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<int> SaveChangesAsync();
}
