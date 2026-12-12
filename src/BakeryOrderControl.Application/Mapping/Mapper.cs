using BakeryOrderControl.Contracts;
using BakeryOrderControl.Domain.Entities;

namespace BakeryOrderControl.Application.Mapping;

public static class Mapper
{
    public static CustomerDto ToDto(Customer c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Phone = c.Phone,
        Email = c.Email,
        Address = c.Address
    };

    public static ProductDto ToDto(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Category = p.Category,
        BasePrice = p.BasePrice,
        FinalPrice = p.CalculatePrice(),
        Servings = (p as Cake)?.Servings,
        Flavor = (p as FlavoredProduct)?.Flavor,
        Units = p switch
        {
            Cookie cookie => cookie.Units,
            Cupcake cupcake => cupcake.Pieces,
            _ => null
        },
        Grams = (p as Bread)?.Grams,
        Milliliters = (p as Drink)?.Milliliters
    };

    public static OrderDto ToDto(Order o) => new()
    {
        Id = o.Id,
        CustomerId = o.CustomerId,
        CustomerName = o.Customer?.Name ?? string.Empty,
        OrderDate = o.OrderDate,
        Status = o.Status.ToString(),
        Total = o.Total,
        Items = o.Items.Select(i => new OrderLineDto
        {
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? string.Empty,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            LineTotal = i.LineTotal
        }).ToList()
    };
}
