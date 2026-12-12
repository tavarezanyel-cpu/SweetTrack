using BakeryOrderControl.WinForms.Services;

namespace BakeryOrderControl.WinForms.Pages;

/// <summary>Start page: a quick summary of the bakery and shortcuts to the most common actions.</summary>
public class HomePage : UserControl
{
    private readonly ApiClient _api;
    private readonly Label _pending = new();
    private readonly Label _delivered = new();
    private readonly Label _customers = new();
    private readonly Label _products = new();
    private readonly DataGridView _recent = new();

    public HomePage(ApiClient api, INavigator navigator)
    {
        _api = api;
        DoubleBuffered = true;
        Padding = new Padding(24, 14, 24, 10);

        // Recent orders (fills what is left)
        var recentCard = Theme.Card();
        recentCard.Margin = new Padding(0, 6, 0, 0);
        _recent.Dock = DockStyle.Fill;
        _recent.ReadOnly = true;
        _recent.AllowUserToAddRows = false;
        _recent.MultiSelect = false;
        _recent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _recent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        recentCard.Controls.Add(_recent);
        recentCard.Controls.Add(Theme.CardTitle("Recent orders"));

        // Shortcuts
        var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 66, Padding = new Padding(0, 10, 0, 6) };
        actions.Controls.Add(ShortcutButton("+  New order", () => navigator.GoTo(PageId.Orders)));
        actions.Controls.Add(ShortcutButton("+  New customer", () => navigator.GoTo(PageId.Customers)));
        actions.Controls.Add(ShortcutButton("+  New product", () => navigator.GoTo(PageId.Products)));

        // Numbers
        var stats = new TableLayoutPanel { Dock = DockStyle.Top, Height = 120, ColumnCount = 4, RowCount = 1 };
        for (var i = 0; i < 4; i++) stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        stats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        stats.Controls.Add(StatCard("Pending orders", _pending, Theme.Warning), 0, 0);
        stats.Controls.Add(StatCard("Delivered orders", _delivered, Theme.Success), 1, 0);
        stats.Controls.Add(StatCard("Customers", _customers, Theme.Primary), 2, 0);
        stats.Controls.Add(StatCard("Products", _products, Theme.Dark), 3, 0);

        var welcome = new Label
        {
            Text = "Welcome back!",
            Dock = DockStyle.Top,
            Height = 52,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = Theme.Dark,
            Tag = "keep"
        };

        // The Fill control goes first; the last control added ends up at the top.
        Controls.Add(recentCard);
        Controls.Add(actions);
        Controls.Add(stats);
        Controls.Add(welcome);

        Theme.Apply(this);
        Load += async (_, _) => await LoadSummaryAsync();
    }

    private static Button ShortcutButton(string text, Action onClick)
    {
        var button = new Button { Text = text, Width = 190, Height = 44 };
        button.Click += (_, _) => onClick();
        return button;
    }

    private static Panel StatCard(string caption, Label number, Color color)
    {
        var card = Theme.Card();
        number.Dock = DockStyle.Fill;
        number.Text = "-";
        number.TextAlign = ContentAlignment.MiddleLeft;
        number.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
        number.ForeColor = color;
        number.Tag = "keep";
        var title = new Label { Text = caption, Dock = DockStyle.Bottom, Height = 26 };
        card.Controls.Add(number);
        card.Controls.Add(title);
        return card;
    }

    private async Task LoadSummaryAsync()
    {
        try
        {
            var orders = _api.GetOrdersAsync();
            var customers = _api.GetCustomersAsync();
            var products = _api.GetProductsAsync();
            await Task.WhenAll(orders, customers, products);
            if (IsDisposed) return;

            _pending.Text = orders.Result.Count(o => o.Status == "Pending").ToString();
            _delivered.Text = orders.Result.Count(o => o.Status == "Delivered").ToString();
            _customers.Text = customers.Result.Count.ToString();
            _products.Text = products.Result.Count.ToString();

            _recent.DataSource = orders.Result
                .Take(8)
                .Select(o => new
                {
                    Id = o.Id,
                    Customer = o.CustomerName,
                    Date = o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                    Status = o.Status,
                    Total = o.Total.ToString("N2")
                })
                .ToList();
            if (_recent.Columns["Id"] is { } id) id.FillWeight = 30;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "SweetTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
