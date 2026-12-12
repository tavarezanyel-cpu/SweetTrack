namespace BakeryOrderControl.Domain.Entities;

public class Drink : Product
{
    public int Milliliters { get; set; } = 250;

    public Drink() { }

    public Drink(string name, decimal basePrice) : base(name, basePrice) { }

    public Drink(string name, decimal basePrice, int milliliters) : base(name, basePrice)
    {
        Milliliters = milliliters;
    }

    public override string Category => "Drink";

    // The base price is per 250 ml.
    public override decimal CalculatePrice() => Math.Round(BasePrice * Milliliters / 250m, 2);

    public override string GetDetails() => $"{Milliliters} ml";
}
