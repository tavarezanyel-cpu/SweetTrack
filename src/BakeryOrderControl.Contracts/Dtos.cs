namespace BakeryOrderControl.Contracts;

// Shared data contracts: the API and the WinForms client talk using only these classes.

public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Cake";     // Cake, Cupcake, Cookie, Bread, Pastry or Drink
    public decimal BasePrice { get; set; }
    public decimal FinalPrice { get; set; }            // calculated by the server with the rule of the category
    public int? Servings { get; set; }                 // Cake
    public string? Flavor { get; set; }                // Cake, Cupcake, Pastry
    public int? Units { get; set; }                    // Cupcake (pieces) and Cookie
    public int? Grams { get; set; }                    // Bread
    public int? Milliliters { get; set; }              // Drink
}

public class OrderLineDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class OrderDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public int CustomerId { get; set; }
    public List<OrderLineDto> Items { get; set; } = new();
}

public class OrderLineRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CreateOrderRequest
{
    public int CustomerId { get; set; }
    public List<OrderLineRequest> Items { get; set; } = new();
}

public class ErrorResponse
{
    public string Error { get; set; } = string.Empty;
}
