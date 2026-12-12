using BakeryOrderControl.WinForms.Pages;
using BakeryOrderControl.WinForms.Services;

namespace BakeryOrderControl.WinForms.Forms;

/// <summary>
/// The only window of the program. A side menu changes the page shown on the right,
/// so everything happens in the same window and "Back" always returns to the start page.
/// </summary>
public class MainForm : Form, INavigator
{
    private readonly ApiClient _api;
    private readonly Panel _content = new() { Dock = DockStyle.Fill };
    private readonly HeaderPanel _header = new("SweetTrack System", string.Empty, 96) { ShowLogo = false };
    private readonly Button _back = new() { Text = "<  Back to Home", Width = 180, Height = 38, Tag = "neutral" };
    private readonly Dictionary<PageId, Button> _menu = new();
    private Control? _current;

    public MainForm(ApiClient api)
    {
        _api = api;
        Text = "SweetTrack System";
        ClientSize = new Size(1300, 780);
        MinimumSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Background;
        Font = new Font("Segoe UI", 10F);

        // ----- right side: title bar + the current page -----
        Theme.StyleButton(_back);
        _back.Click += (_, _) => GoTo(PageId.Home);
        _header.Controls.Add(_back);
        _header.SizeChanged += (_, _) => PlaceBackButton();
        PlaceBackButton();

        var main = new Panel { Dock = DockStyle.Fill };
        main.Controls.Add(_content);
        main.Controls.Add(_header);

        // ----- left side: menu -----
        var menuPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Theme.Dark,
            Padding = new Padding(0, 10, 0, 0)
        };
        AddMenuItem(menuPanel, PageId.Home, "Home");
        AddMenuItem(menuPanel, PageId.Customers, "Customers");
        AddMenuItem(menuPanel, PageId.Products, "Products");
        AddMenuItem(menuPanel, PageId.Orders, "Orders");

        var exit = MenuButton("Exit");
        exit.Dock = DockStyle.Bottom;
        exit.Click += (_, _) => Close();

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 240, BackColor = Theme.Dark };
        sidebar.Controls.Add(menuPanel);
        sidebar.Controls.Add(exit);
        sidebar.Controls.Add(BuildBrand());

        // The Fill control goes first; the last control added ends up at the outer edge.
        Controls.Add(main);
        Controls.Add(sidebar);

        GoTo(PageId.Home);
    }

    public void GoTo(PageId page)
    {
        Control view = page switch
        {
            PageId.Customers => new CustomersPage(_api),
            PageId.Products => new ProductsPage(_api),
            PageId.Orders => new OrdersPage(_api),
            _ => new HomePage(_api, this)
        };

        var (title, subtitle) = page switch
        {
            PageId.Customers => ("Customers", "Register, edit and find your customers"),
            PageId.Products => ("Products", "Cakes, cupcakes, cookies, bread, pastries and drinks"),
            PageId.Orders => ("Orders", "Create orders and follow their delivery"),
            _ => ("SweetTrack System", "Order control for bakeries")
        };
        _header.SetText(title, subtitle);
        _back.Visible = page != PageId.Home;

        view.Dock = DockStyle.Fill;
        var previous = _current;
        _content.Controls.Add(view);
        _current = view;
        if (previous is not null)
        {
            _content.Controls.Remove(previous);
            previous.Dispose();
        }

        foreach (var (id, button) in _menu)
            button.BackColor = id == page ? Theme.Primary : Theme.Dark;
    }

    private void PlaceBackButton() =>
        _back.Location = new Point(_header.Width - _back.Width - 28, (_header.Height - _back.Height) / 2);

    private void AddMenuItem(FlowLayoutPanel panel, PageId page, string text)
    {
        var button = MenuButton(text);
        button.Click += (_, _) => GoTo(page);
        _menu[page] = button;
        panel.Controls.Add(button);
    }

    private static Button MenuButton(string text) => new()
    {
        Text = "     " + text,
        Width = 240,
        Height = 54,
        Margin = Padding.Empty,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.FromArgb(120, 76, 56) },
        BackColor = Theme.Dark,
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 12F, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleLeft,
        Cursor = Cursors.Hand,
        UseVisualStyleBackColor = false
    };

    private static Panel BuildBrand()
    {
        var brand = new Panel { Dock = DockStyle.Top, Height = 212, BackColor = Theme.Dark };
        var tagline = new Label
        {
            Text = "Order control for bakeries",
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(235, 210, 200),
            Font = new Font("Segoe UI", 9.5F)
        };
        var name = new Label
        {
            Text = "SweetTrack",
            Dock = DockStyle.Top,
            Height = 42,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold)
        };
        var logo = new PictureBox
        {
            Image = Theme.Logo,
            SizeMode = PictureBoxSizeMode.Zoom,
            Dock = DockStyle.Top,
            Height = 142,
            Padding = new Padding(0, 14, 0, 0)
        };

        // Docked from the bottom up: the picture ends up first (at the top).
        brand.Controls.Add(tagline);
        brand.Controls.Add(name);
        brand.Controls.Add(logo);
        return brand;
    }
}
