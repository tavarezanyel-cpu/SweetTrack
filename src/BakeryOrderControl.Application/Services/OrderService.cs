using BakeryOrderControl.Application.Exceptions;
using BakeryOrderControl.Application.Interfaces;
using BakeryOrderControl.Application.Mapping;
using BakeryOrderControl.Contracts;
using BakeryOrderControl.Domain.Entities;
using BakeryOrderControl.Domain.Exceptions;

namespace BakeryOrderControl.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;
    private readonly IRepository<Customer> _customers;
    private readonly IRepository<Product> _products;

    public OrderService(IOrderRepository orders, IRepository<Customer> customers, IRepository<Product> products)
    {
        _orders = orders;
        _customers = customers;
        _products = products;
    }

    public async Task<List<OrderDto>> GetAllAsync() => ToDtos(await _orders.SearchWithDetailsAsync());

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
            throw new DomainException("An order needs at least one item.");

        var customer = await _customers.GetByIdAsync(request.CustomerId)
            ?? throw new NotFoundException("The customer was not found.");

        // One query for all the products instead of one query per line.
        var ids = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = (await _products.FindAsync(p => ids.Contains(p.Id))).ToDictionary(p => p.Id);

        var order = new Order(customer.Id);
        foreach (var line in request.Items)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
                throw new NotFoundException($"Product {line.ProductId} was not found.");
            order.AddItem(product, line.Quantity);
        }

        await _orders.AddAsync(order);
        await _orders.SaveChangesAsync();
        return await FindAsync(order.Id);
    }

    public async Task<OrderDto> MarkAsDeliveredAsync(int id)
    {
        var order = await GetEntityAsync(id);
        order.MarkAsDelivered();
        _orders.Update(order);
        await _orders.SaveChangesAsync();
        return await FindAsync(id);
    }

    public async Task<OrderDto> CancelAsync(int id)
    {
        var order = await GetEntityAsync(id);
        order.Cancel();
        _orders.Update(order);
        await _orders.SaveChangesAsync();
        return await FindAsync(id);
    }

    // ----- Overloads -----
    public async Task<OrderDto> FindAsync(int id) =>
        Mapper.ToDto(await _orders.GetWithDetailsAsync(id) ?? throw new NotFoundException($"Order {id} was not found."));

    public async Task<List<OrderDto>> FindAsync(string customer)
    {
        // A number searches by customer ID (or name); any other text searches by name.
        if (int.TryParse(customer.Trim().TrimStart('#'), out var customerId))
            return ToDtos(await _orders.SearchWithDetailsAsync(o => o.CustomerId == customerId || o.Customer!.Name.Contains(customer)));

        return ToDtos(await _orders.SearchWithDetailsAsync(o => o.Customer!.Name.Contains(customer)));
    }

    public async Task<List<OrderDto>> FindAsync(DateTime date)
    {
        var start = date.Date;
        var end = start.AddDays(1);
        return ToDtos(await _orders.SearchWithDetailsAsync(o => o.OrderDate >= start && o.OrderDate < end));
    }

    private async Task<Order> GetEntityAsync(int id) =>
        await _orders.GetByIdAsync(id) ?? throw new NotFoundException($"Order {id} was not found.");

    private static List<OrderDto> ToDtos(List<Order> orders) =>
        orders.OrderByDescending(o => o.OrderDate).Select(Mapper.ToDto).ToList();
}
