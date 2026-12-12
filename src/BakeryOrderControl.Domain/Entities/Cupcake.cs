namespace BakeryOrderControl.Domain.Entities;

public class Cupcake : FlavoredProduct
{
    public int Pieces { get; set; } = 6;

    public Cupcake() { }

    public Cupcake(string name, decimal basePrice, string flavor) : base(name, basePrice, flavor) { }

    public Cupcake(string name, decimal basePrice, int pieces, string flavor) : base(name, basePrice, flavor)
    {
        Pieces = pieces;
    }

    public override string Category => "Cupcake";

    // The base price is the price of one cupcake.
    public override decimal CalculatePrice() => BasePrice * Pieces;

    public override string GetDetails() => $"{Pieces} pieces, {Flavor}";
}
