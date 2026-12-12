using System.Linq.Expressions;
using BakeryOrderControl.Application.Interfaces;
using BakeryOrderControl.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BakeryOrderControl.Persistence;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(BakeryDbContext context) : base(context) { }

    private IQueryable<Order> WithDetails() =>
        Set.AsNoTracking()
           .Include(o => o.Customer)
           .Include(o => o.Items).ThenInclude(i => i.Product)
           .AsSplitQuery();

    public Task<Order?> GetWithDetailsAsync(int id) =>
        WithDetails().FirstOrDefaultAsync(o => o.Id == id);

    public Task<List<Order>> SearchWithDetailsAsync(Expression<Func<Order, bool>>? predicate = null)
    {
        var query = WithDetails();
        if (predicate is not null) query = query.Where(predicate);
        return query.ToListAsync();
    }

    public Task<bool> AnyForCustomerAsync(int customerId) =>
        Set.AnyAsync(o => o.CustomerId == customerId);

    public Task<bool> AnyForProductAsync(int productId) =>
        Context.OrderItems.AnyAsync(i => i.ProductId == productId);
}
