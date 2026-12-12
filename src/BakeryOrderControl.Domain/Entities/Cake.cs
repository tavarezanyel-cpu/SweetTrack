namespace BakeryOrderControl.Domain.Entities;

public class Cake : FlavoredProduct
{
    private const int BaseServings = 8;
    private const decimal ExtraServingPrice = 5m;

    public int Servings { get; set; } = BaseServings;

    public Cake() { }

    public Cake(string name, decimal basePrice, string flavor) : base(name, basePrice, flavor) { }

    public Cake(string name, decimal basePrice, int servings, string flavor) : base(name, basePrice, flavor)
    {
        Servings = servings;
    }

    public override string Category => "Cake";

    // The base price covers 8 servings; each extra serving adds a fixed amount.
    public override decimal CalculatePrice() =>
        BasePrice + Math.Max(0, Servings - BaseServings) * ExtraServingPrice;

    public override string GetDetails() => $"{Servings} servings, {Flavor}";
}
