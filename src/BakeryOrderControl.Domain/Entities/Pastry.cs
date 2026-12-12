namespace BakeryOrderControl.Domain.Entities;

public class Pastry : FlavoredProduct
{
    public Pastry() { }

    public Pastry(string name, decimal basePrice, string flavor) : base(name, basePrice, flavor) { }

    public override string Category => "Pastry";

    // One piece, flat price.
    public override decimal CalculatePrice() => BasePrice;

    public override string GetDetails() => $"Filling: {Flavor}";
}
