using System.ComponentModel;
using BakeryOrderControl.Contracts;
using BakeryOrderControl.WinForms.Services;
using BakeryOrderControl.WinForms.Widgets;

namespace BakeryOrderControl.WinForms.Pages;

public class OrdersPage : UserControl
{
    private readonly ApiClient _api;

    // Switch between the two views of the page
    private readonly Button _newTab = new() { Text = "New order", Width = 160 };
    private readonly Button _historyTab = new() { Text = "Order history", Width = 160 };
    private readonly Panel _newPanel = new() { Dock = DockStyle.Fill };
    private readonly Panel _historyPanel = new() { Dock = DockStyle.Fill };
    private readonly Label _status = new();

    // ----- New order -----
    private readonly SearchList<CustomerDto> _customerList;
    private readonly SearchList<ProductDto> _productList;
    private readonly Label _chosenCustomerLabel = new();
    private readonly NumericUpDown _quantity = new() { Minimum = 1, Maximum = 1000, Value = 1, Width = 70 };
    private readonly BindingList<OrderLineDto> _lines = new();
    private readonly DataGridView _linesGrid = new();
    private readonly Label _total = new();
    private CustomerDto? _chosenCustomer;

    // ----- Order history -----
    private readonly DataGridView _historyGrid = new();
    private readonly TextBox _filterCustomer = new() { Width = 220, PlaceholderText = "Customer name or ID" };
    private readonly DateTimePicker _filterDate = new() { ShowCheckBox = true, Checked = false, Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly ComboBox _filterStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
    private readonly Label _detailTitle = new();
    private readonly DataGridView _detailGrid = new();
    private readonly Label _detailTotal = new();
    private readonly Button _deliverButton = new() { Text = "Mark as delivered", AutoSize = true, Enabled = false };
    private readonly Button _cancelButton = new() { Text = "Cancel order", AutoSize = true, Tag = "danger", Enabled = false };

    public OrdersPage(ApiClient api)
    {
        _api = api;
        DoubleBuffered = true;
        Padding = new Padding(18, 12, 18, 6);

        _customerList = new SearchList<CustomerDto>(
            "Type a name, ID or phone to find a customer...",
            c => $"{c.Name}    (ID {c.Id})    {c.Phone}",
            (c, text) => c.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                         || c.Id.ToString() == text.TrimStart('#')
                         || c.Phone.Contains(text));

        _productList = new SearchList<ProductDto>(
            "Type a name, category or ID to find a product...",
            p => $"{p.Name}    [{p.Category}]    RD$ {p.FinalPrice:N2}",
            (p, text) => p.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                         || p.Category.Contains(text, StringComparison.OrdinalIgnoreCase)
                         || p.Id.ToString() == text.TrimStart('#'));

        BuildLayout();
        Theme.Apply(this);
        StyleCustomParts();
        ShowTab(newOrder: true);

        Load += async (_, _) =>
        {
            if (_linesGrid.Columns["ProductId"] is { } productId) productId.Visible = false;
            await LoadCatalogAsync();
            await LoadOrdersAsync();
        };
    }

    // =====================================================================
    // Layout
    // =====================================================================
    private void BuildLayout()
    {
        // ----- tabs -----
        _newTab.Click += (_, _) => ShowTab(newOrder: true);
        _historyTab.Click += async (_, _) =>
        {
            ShowTab(newOrder: false);
            await LoadOrdersAsync();
        };
        var tabs = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(0, 6, 0, 6) };
        tabs.Controls.Add(_newTab);
        tabs.Controls.Add(_historyTab);

        _status.Dock = DockStyle.Bottom;
        _status.Height = 30;
        _status.TextAlign = ContentAlignment.MiddleLeft;

        BuildNewOrderPanel();
        BuildHistoryPanel();

        Controls.Add(_newPanel);
        Controls.Add(_historyPanel);
        Controls.Add(_status);
        Controls.Add(tabs);
    }

    private void BuildNewOrderPanel()
    {
        var columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // 1. Customer: search + list + the chosen customer
        var customerCard = Theme.Card();
        _customerList.Dock = DockStyle.Fill;
        _customerList.SelectedChanged += (_, _) => ChooseCustomer();
        _chosenCustomerLabel.Dock = DockStyle.Bottom;
        _chosenCustomerLabel.Height = 56;
        _chosenCustomerLabel.Text = "No customer selected yet.";
        customerCard.Controls.Add(_customerList);
        customerCard.Controls.Add(_chosenCustomerLabel);
        customerCard.Controls.Add(Theme.CardTitle("1. Customer"));

        // 2. Products: search + list + quantity + add
        var productCard = Theme.Card();
        _productList.Dock = DockStyle.Fill;
        _productList.ItemActivated += (_, _) => AddLine();
        var addButton = new Button { Text = "Add to order", AutoSize = true };
        addButton.Click += (_, _) => AddLine();
        var addBar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, Padding = new Padding(0, 10, 0, 0) };
        addBar.Controls.Add(new Label { Text = "Quantity:", AutoSize = true, Margin = new Padding(3, 8, 6, 0) });
        addBar.Controls.Add(_quantity);
        addBar.Controls.Add(addButton);
        productCard.Controls.Add(_productList);
        productCard.Controls.Add(addBar);
        productCard.Controls.Add(Theme.CardTitle("2. Products"));

        // 3. Summary: lines + total + create
        var summaryCard = Theme.Card();
        ConfigureGrid(_linesGrid);
        _linesGrid.DataSource = _lines;
        var removeButton = new Button { Text = "Remove item", AutoSize = true, Tag = "neutral" };
        removeButton.Click += (_, _) => RemoveLine();
        var createButton = new Button { Text = "Create order", AutoSize = true };
        createButton.Click += async (_, _) => await CreateOrderAsync();
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 0) };
        buttons.Controls.Add(removeButton);
        buttons.Controls.Add(createButton);
        _total.Dock = DockStyle.Top;
        _total.Height = 42;
        _total.Text = "Total: RD$ 0.00";
        var summaryBar = new Panel { Dock = DockStyle.Bottom, Height = 104 };
        summaryBar.Controls.Add(buttons);
        summaryBar.Controls.Add(_total);
        summaryCard.Controls.Add(_linesGrid);
        summaryCard.Controls.Add(summaryBar);
        summaryCard.Controls.Add(Theme.CardTitle("3. Order summary"));

        columns.Controls.Add(customerCard, 0, 0);
        columns.Controls.Add(productCard, 1, 0);
        columns.Controls.Add(summaryCard, 2, 0);
        _newPanel.Controls.Add(columns);
    }

    private void BuildHistoryPanel()
    {
        var columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Left: filters + orders
        var listCard = Theme.Card();
        ConfigureGrid(_historyGrid);
        _historyGrid.SelectionChanged += (_, _) => ShowDetails();
        _historyGrid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.Value is not string status) return;
            if (_historyGrid.Columns[e.ColumnIndex].Name != "Status") return;
            e.CellStyle.ForeColor = status switch
            {
                "Delivered" => Theme.Success,
                "Cancelled" => Theme.Danger,
                _ => Theme.Warning
            };
        };

        _filterStatus.Items.AddRange(new object[] { "All", "Pending", "Delivered", "Cancelled" });
        _filterStatus.SelectedIndex = 0;
        _filterCustomer.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await LoadOrdersAsync();
        };
        var searchButton = new Button { Text = "Search", AutoSize = true };
        searchButton.Click += async (_, _) => await LoadOrdersAsync();
        var clearButton = new Button { Text = "Clear", AutoSize = true, Tag = "neutral" };
        clearButton.Click += async (_, _) =>
        {
            _filterCustomer.Clear();
            _filterDate.Checked = false;
            _filterStatus.SelectedIndex = 0;
            await LoadOrdersAsync();
        };
        var filters = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(0, 6, 0, 0) };
        filters.Controls.Add(_filterCustomer);
        filters.Controls.Add(_filterDate);
        filters.Controls.Add(_filterStatus);
        filters.Controls.Add(searchButton);
        filters.Controls.Add(clearButton);
        listCard.Controls.Add(_historyGrid);
        listCard.Controls.Add(filters);
        listCard.Controls.Add(Theme.CardTitle("Orders"));

        // Right: details of the selected order + actions
        var detailCard = Theme.Card();
        ConfigureGrid(_detailGrid);
        _deliverButton.Click += async (_, _) => await ChangeStatusAsync(deliver: true);
        _cancelButton.Click += async (_, _) => await ChangeStatusAsync(deliver: false);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, Padding = new Padding(0, 8, 0, 0) };
        actions.Controls.Add(_deliverButton);
        actions.Controls.Add(_cancelButton);
        _detailTotal.Dock = DockStyle.Bottom;
        _detailTotal.Height = 40;
        _detailTotal.Text = string.Empty;
        _detailTitle.Dock = DockStyle.Top;
        _detailTitle.Height = 58;
        _detailTitle.Text = "Select an order to see its details.";
        detailCard.Controls.Add(_detailGrid);
        detailCard.Controls.Add(_detailTotal);
        detailCard.Controls.Add(actions);
        detailCard.Controls.Add(_detailTitle);
        detailCard.Controls.Add(Theme.CardTitle("Order details"));

        columns.Controls.Add(listCard, 0, 0);
        columns.Controls.Add(detailCard, 1, 0);
        _historyPanel.Controls.Add(columns);
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    // Colors and fonts that the generic theme does not know about.
    private void StyleCustomParts()
    {
        _chosenCustomerLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        _chosenCustomerLabel.ForeColor = Theme.Neutral;
        _total.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _total.ForeColor = Theme.Primary;
        _detailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _detailTotal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _detailTotal.ForeColor = Theme.Primary;
        _status.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _status.ForeColor = Theme.Primary;
    }

    private void ShowTab(bool newOrder)
    {
        _newPanel.Visible = newOrder;
        _historyPanel.Visible = !newOrder;
        _newTab.BackColor = newOrder ? Theme.Primary : Theme.Neutral;
        _historyTab.BackColor = newOrder ? Theme.Neutral : Theme.Primary;
        _status.Text = string.Empty;
    }

    // =====================================================================
    // New order
    // =====================================================================
    private async Task LoadCatalogAsync()
    {
        try
        {
            var customers = _api.GetCustomersAsync();
            var products = _api.GetProductsAsync();
            await Task.WhenAll(customers, products);
            if (IsDisposed) return;
            _customerList.SetItems(customers.Result);
            _productList.SetItems(products.Result);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void ChooseCustomer()
    {
        // Typing in the search box never un-selects the customer already chosen.
        if (_customerList.Selected is not { } customer) return;
        _chosenCustomer = customer;
        _chosenCustomerLabel.Text = $"Selected: {customer.Name}  (ID {customer.Id})";
        _chosenCustomerLabel.ForeColor = Theme.Success;
    }

    private void AddLine()
    {
        if (_productList.Selected is not { } product)
        {
            Warn("Select a product from the list first.");
            return;
        }

        var quantity = (int)_quantity.Value;
        var existing = _lines.FirstOrDefault(l => l.ProductId == product.Id);
        if (existing is not null)
        {
            existing.Quantity += quantity;
            existing.LineTotal = existing.UnitPrice * existing.Quantity;
            _lines.ResetBindings();
        }
        else
        {
            _lines.Add(new OrderLineDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = quantity,
                UnitPrice = product.FinalPrice,
                LineTotal = product.FinalPrice * quantity
            });
        }

        _quantity.Value = 1;
        _status.Text = $"{product.Name} added to the order.";
        UpdateTotal();
    }

    private void RemoveLine()
    {
        if (_linesGrid.CurrentRow?.DataBoundItem is not OrderLineDto line) return;
        _lines.Remove(line);
        UpdateTotal();
    }

    private void UpdateTotal() => _total.Text = $"Total: RD$ {_lines.Sum(l => l.LineTotal):N2}";

    private async Task CreateOrderAsync()
    {
        if (_chosenCustomer is null)
        {
            Warn("Select a customer first.");
            return;
        }
        if (_lines.Count == 0)
        {
            Warn("Add at least one product to the order.");
            return;
        }

        try
        {
            var created = await _api.CreateOrderAsync(new CreateOrderRequest
            {
                CustomerId = _chosenCustomer.Id,
                Items = _lines.Select(l => new OrderLineRequest { ProductId = l.ProductId, Quantity = l.Quantity }).ToList()
            });
            if (IsDisposed) return;

            _lines.Clear();
            UpdateTotal();
            _chosenCustomer = null;
            _customerList.ClearSearch();
            _productList.ClearSearch();
            _chosenCustomerLabel.Text = "No customer selected yet.";
            _chosenCustomerLabel.ForeColor = Theme.Neutral;
            _status.Text = $"Order #{created.Id} created for {created.CustomerName}.";
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    // =====================================================================
    // Order history
    // =====================================================================
    private async Task LoadOrdersAsync()
    {
        try
        {
            DateTime? date = _filterDate.Checked ? _filterDate.Value.Date : null;
            var orders = await _api.GetOrdersAsync(_filterCustomer.Text.Trim(), date);
            if (IsDisposed) return;

            var status = _filterStatus.SelectedItem as string;
            if (status is not null && status != "All")
                orders = orders.Where(o => o.Status == status).ToList();

            _historyGrid.DataSource = orders;
            ConfigureHistoryColumns();
            ShowDetails();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void ConfigureHistoryColumns()
    {
        if (_historyGrid.Columns["CustomerId"] is { } customerId) customerId.Visible = false;
        if (_historyGrid.Columns["Items"] is { } items) items.Visible = false;
        if (_historyGrid.Columns["Id"] is { } id) id.FillWeight = 35;
        if (_historyGrid.Columns["CustomerName"] is { } name) name.HeaderText = "Customer";
        if (_historyGrid.Columns["OrderDate"] is { } date)
        {
            date.HeaderText = "Date";
            date.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            date.FillWeight = 80;
        }
        if (_historyGrid.Columns["Total"] is { } total) total.DefaultCellStyle.Format = "N2";
    }

    private void ShowDetails()
    {
        if (_historyGrid.CurrentRow?.DataBoundItem is OrderDto order)
        {
            _detailTitle.Text = $"Order #{order.Id}  -  {order.Status}{Environment.NewLine}{order.CustomerName}";
            _detailGrid.DataSource = order.Items;
            if (_detailGrid.Columns["ProductId"] is { } productId) productId.Visible = false;
            if (_detailGrid.Columns["ProductName"] is { } name) name.HeaderText = "Product";
            if (_detailGrid.Columns["Quantity"] is { } quantity) quantity.FillWeight = 45;
            _detailTotal.Text = $"Total: RD$ {order.Total:N2}";

            // Only pending orders can be delivered or cancelled.
            var pending = order.Status == "Pending";
            _deliverButton.Enabled = pending;
            _cancelButton.Enabled = pending;
        }
        else
        {
            _detailTitle.Text = "Select an order to see its details.";
            _detailGrid.DataSource = null;
            _detailTotal.Text = string.Empty;
            _deliverButton.Enabled = false;
            _cancelButton.Enabled = false;
        }
    }

    private async Task ChangeStatusAsync(bool deliver)
    {
        if (_historyGrid.CurrentRow?.DataBoundItem is not OrderDto order) return;

        if (!deliver &&
            MessageBox.Show($"Cancel order #{order.Id}?", "SweetTrack", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            if (deliver) await _api.DeliverOrderAsync(order.Id);
            else await _api.CancelOrderAsync(order.Id);
            if (IsDisposed) return;

            await LoadOrdersAsync();
            _status.Text = deliver ? $"Order #{order.Id} marked as delivered." : $"Order #{order.Id} cancelled.";
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private static void Warn(string message) =>
        MessageBox.Show(message, "SweetTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private static void ShowError(Exception ex) =>
        MessageBox.Show(ex.Message, "SweetTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
