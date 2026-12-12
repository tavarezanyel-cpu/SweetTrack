using System.Linq.Expressions;
using BakeryOrderControl.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BakeryOrderControl.Persistence;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly BakeryDbContext Context;

    public Repository(BakeryDbContext context) => Context = context;

    protected DbSet<T> Set => Context.Set<T>();

    // Read-only queries use AsNoTracking: less memory and faster.
    public Task<List<T>> GetAllAsync() => Set.AsNoTracking().ToListAsync();

    public async Task<T?> GetByIdAsync(int id) => await Set.FindAsync(id);

    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
        Set.AsNoTracking().Where(predicate).ToListAsync();

    public async Task AddAsync(T entity) => await Set.AddAsync(entity);

    public void Update(T entity) => Set.Update(entity);

    public void Remove(T entity) => Set.Remove(entity);

    public Task<int> SaveChangesAsync() => Context.SaveChangesAsync();
}
