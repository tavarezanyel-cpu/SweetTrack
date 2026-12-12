using BakeryOrderControl.Contracts;
using BakeryOrderControl.WinForms.Services;

namespace BakeryOrderControl.WinForms.Pages;

public class ProductsPage : BaseCrudPage<ProductDto>
{
    // The pricing rule of each category (the server applies the same rules).
    private static readonly Dictionary<string, string> Rules = new()
    {
        ["Cake"] = "The base price covers 8 servings. Each extra serving adds RD$ 5.",
        ["Cupcake"] = "The base price is for ONE cupcake. Final price = base price x pieces.",
        ["Cookie"] = "The base price is for a dozen. Final price = base price x units / 12.",
        ["Bread"] = "The base price is for 500 g. Final price = base price x grams / 500.",
        ["Pastry"] = "The base price is for one piece (flat price).",
        ["Drink"] = "The base price is for 250 ml. Final price = base price x milliliters / 250."
    };

    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _name = new();
    private readonly NumericUpDown _price = new() { DecimalPlaces = 2, Maximum = 1000000, Minimum = 0 };
    private readonly TextBox _flavor = new();
    private readonly NumericUpDown _servings = new() { Minimum = 1, Maximum = 500, Value = 8 };
    private readonly NumericUpDown _units = new() { Minimum = 1, Maximum = 1000, Value = 6 };
    private readonly NumericUpDown _grams = new() { Minimum = 50, Maximum = 20000, Increment = 50, Value = 500 };
    private readonly NumericUpDown _milliliters = new() { Minimum = 50, Maximum = 5000, Increment = 50, Value = 250 };
    private readonly Label _rule = new() { Tag = "keep", ForeColor = Theme.Neutral };

    public ProductsPage(ApiClient api) : base(api, "Search by name, category or ID...") { }

    protected override async Task<List<ProductDto>> LoadAsync(string? search)
    {
        var products = await Api.GetProductsAsync();
        if (string.IsNullOrWhiteSpace(search)) return products;

        var text = search.Trim().TrimStart('#');
        return products
            .Where(p => p.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                     || p.Category.Contains(text, StringComparison.OrdinalIgnoreCase)
                     || p.Id.ToString() == text)
            .ToList();
    }

    protected override Task SaveAsync(ProductDto item) => Api.SaveProductAsync(item);
    protected override Task DeleteAsync(ProductDto item) => Api.DeleteProductAsync(item.Id);

    protected override void CustomizeGrid(DataGridView grid)
    {
        Rename(grid, "BasePrice", "Base price");
        Rename(grid, "FinalPrice", "Final price");
        Rename(grid, "Milliliters", "Ml");
    }

    private static void Rename(DataGridView grid, string column, string header)
    {
        if (grid.Columns[column] is { } c) c.HeaderText = header;
    }

    protected override void BuildEditorFields()
    {
        _category.Items.AddRange(new object[] { "Cake", "Cupcake", "Cookie", "Bread", "Pastry", "Drink" });
        _category.SelectedIndex = 0;
        _category.SelectedIndexChanged += (_, _) => UpdateFieldState();

        AddField("Category", _category);
        AddField("Name", _name);
        AddField("Base price", _price);
        AddField("Flavor", _flavor);
        AddField("Servings", _servings);
        AddField("Units", _units);
        AddField("Grams", _grams);
        AddField("Milliliters", _milliliters);
        AddWide(_rule, 60);
        UpdateFieldState();
    }

    protected override void ShowItem(ProductDto item)
    {
        _category.SelectedItem = item.Category;
        _category.Enabled = item.Id == 0;       // the category cannot change after creation
        _name.Text = item.Name;
        _price.Value = Math.Min(_price.Maximum, item.BasePrice);
        _flavor.Text = item.Flavor ?? string.Empty;
        _servings.Value = Clamp(_servings, item.Servings ?? 8);
        _units.Value = Clamp(_units, item.Units ?? (item.Category == "Cookie" ? 12 : 6));
        _grams.Value = Clamp(_grams, item.Grams ?? 500);
        _milliliters.Value = Clamp(_milliliters, item.Milliliters ?? 250);
        UpdateFieldState();
    }

    protected override ProductDto ReadItem(ProductDto current)
    {
        var category = (string?)_category.SelectedItem ?? "Cake";
        return new ProductDto
        {
            Id = current.Id,
            Category = category,
            Name = _name.Text,
            BasePrice = _price.Value,
            Flavor = category is "Cake" or "Cupcake" or "Pastry" ? _flavor.Text : null,
            Servings = category == "Cake" ? (int)_servings.Value : null,
            Units = category is "Cookie" or "Cupcake" ? (int)_units.Value : null,
            Grams = category == "Bread" ? (int)_grams.Value : null,
            Milliliters = category == "Drink" ? (int)_milliliters.Value : null
        };
    }

    private static decimal Clamp(NumericUpDown box, int value) =>
        Math.Clamp(value, (int)box.Minimum, (int)box.Maximum);

    // Only the fields that belong to the selected category are enabled.
    private void UpdateFieldState()
    {
        var category = (string?)_category.SelectedItem ?? "Cake";
        _flavor.Enabled = category is "Cake" or "Cupcake" or "Pastry";
        _servings.Enabled = category == "Cake";
        _units.Enabled = category is "Cookie" or "Cupcake";
        _grams.Enabled = category == "Bread";
        _milliliters.Enabled = category == "Drink";
        _rule.Text = Rules.TryGetValue(category, out var rule) ? rule : string.Empty;
    }
}
