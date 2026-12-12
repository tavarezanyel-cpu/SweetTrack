using BakeryOrderControl.Domain.Entities;

namespace BakeryOrderControl.Persistence;

/// <summary>Fills an empty database with a small catalog so the program is usable from the first run.</summary>
public static class DbSeeder
{
    public static void Seed(BakeryDbContext db)
    {
        if (db.Products.Any()) return;

        db.Products.AddRange(
            new Cake("Chocolate Cake", 800m, 8, "Chocolate"),
            new Cake("Vanilla Cake", 700m, 8, "Vanilla"),
            new Cake("Red Velvet Cake", 950m, 12, "Red velvet"),
            new Cupcake("Vanilla Cupcakes", 75m, 6, "Vanilla"),
            new Cupcake("Chocolate Cupcakes", 80m, 6, "Chocolate"),
            new Cookie("Chocolate Chip Cookies", 300m, 12),
            new Cookie("Oatmeal Cookies", 280m, 12),
            new Bread("Sweet Bread", 150m, 500),
            new Bread("Whole Wheat Bread", 170m, 500),
            new Pastry("Guava Pastelito", 60m, "Guava"),
            new Pastry("Cheese Pastelito", 60m, "Cheese"),
            new Drink("Fresh Orange Juice", 120m, 500),
            new Drink("Hot Chocolate", 100m, 250));

        db.SaveChanges();
    }
}
