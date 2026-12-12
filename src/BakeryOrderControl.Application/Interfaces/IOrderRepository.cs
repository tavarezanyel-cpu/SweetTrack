using System.Linq.Expressions;
using BakeryOrderControl.Domain.Entities;

namespace BakeryOrderControl.Application.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetWithDetailsAsync(int id);
    Task<List<Order>> SearchWithDetailsAsync(Expression<Func<Order, bool>>? predicate = null);
    Task<bool> AnyForCustomerAsync(int customerId);
    Task<bool> AnyForProductAsync(int productId);
}
