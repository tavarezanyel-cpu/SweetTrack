namespace BakeryOrderControl.Domain.Entities;

public class Bread : Product
{
    public int Grams { get; set; } = 500;

    public Bread() { }

    public Bread(string name, decimal basePrice) : base(name, basePrice) { }

    public Bread(string name, decimal basePrice, int grams) : base(name, basePrice)
    {
        Grams = grams;
    }

    public override string Category => "Bread";

    // The base price is per 500 g.
    public override decimal CalculatePrice() => Math.Round(BasePrice * Grams / 500m, 2);

    public override string GetDetails() => $"{Grams} g";
}
