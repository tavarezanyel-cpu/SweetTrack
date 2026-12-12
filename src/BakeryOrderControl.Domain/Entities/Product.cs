namespace BakeryOrderControl.Domain.Entities;

/// <summary>Abstract base class for everything the bakery sells.</summary>
public abstract class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }

    protected Product() { }                      // required by EF Core

    protected Product(string name, decimal basePrice)
    {
        Name = name;
        BasePrice = basePrice;
    }

    public abstract string Category { get; }

    /// <summary>Final unit price. Every product type has its own pricing rule.</summary>
    public abstract decimal CalculatePrice();

    public abstract string GetDetails();
}
