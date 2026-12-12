using BakeryOrderControl.Domain.Exceptions;

namespace BakeryOrderControl.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public List<OrderItem> Items { get; set; } = new();

    public decimal Total => Items.Sum(i => i.LineTotal);

    public Order() { }

    public Order(int customerId)
    {
        CustomerId = customerId;
    }

    public Order(int customerId, DateTime orderDate) : this(customerId)
    {
        OrderDate = orderDate;
    }

    // ----- Method overloading -----
    public void AddItem(Product product) => AddItem(product, 1);

    public void AddItem(Product product, int quantity)
    {
        EnsurePending();
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        var existing = Items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existing is not null)
            existing.Quantity += quantity;
        else
            Items.Add(new OrderItem(product.Id, quantity, product.CalculatePrice()));
    }

    public void MarkAsDelivered()
    {
        EnsurePending();
        Status = OrderStatus.Delivered;
    }

    public void Cancel()
    {
        EnsurePending();
        Status = OrderStatus.Cancelled;
    }

    private void EnsurePending()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException($"The order is already {Status} and cannot be changed.");
    }
}
