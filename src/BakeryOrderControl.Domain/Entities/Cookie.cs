namespace BakeryOrderControl.Domain.Entities;

public class Cookie : Product
{
    public int Units { get; set; } = 12;

    public Cookie() { }

    public Cookie(string name, decimal basePrice) : base(name, basePrice) { }

    public Cookie(string name, decimal basePrice, int units) : base(name, basePrice)
    {
        Units = units;
    }

    public override string Category => "Cookie";

    // Base price is per dozen.
    public override decimal CalculatePrice() => Math.Round(BasePrice * Units / 12m, 2);

    public override string GetDetails() => $"{Units} units";
}
