namespace BakeryOrderControl.Domain.Entities;

/// <summary>Second level of the hierarchy: products that have a flavor (Cake, Cupcake, Pastry).</summary>
public abstract class FlavoredProduct : Product
{
    public string Flavor { get; set; } = string.Empty;

    protected FlavoredProduct() { }

    protected FlavoredProduct(string name, decimal basePrice, string flavor) : base(name, basePrice)
    {
        Flavor = flavor;
    }
}
