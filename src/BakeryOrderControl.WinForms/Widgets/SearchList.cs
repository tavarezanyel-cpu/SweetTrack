namespace BakeryOrderControl.WinForms.Widgets;

/// <summary>
/// A search box with a list below it. While the user types, the list only shows the matching items,
/// so it is easy to find one record among hundreds (by name, ID, etc.).
/// </summary>
public class SearchList<T> : UserControl where T : class
{
    private readonly TextBox _box = new() { Dock = DockStyle.Top };
    private readonly ListBox _list = new()
    {
        Dock = DockStyle.Fill,
        IntegralHeight = false,
        ItemHeight = 24,
        BorderStyle = BorderStyle.FixedSingle
    };

    private readonly Func<T, string> _display;
    private readonly Func<T, string, bool> _matches;
    private List<T> _items = new();

    /// <summary>Raised when the user picks an item (click, arrow keys or Enter).</summary>
    public event EventHandler? SelectedChanged;

    /// <summary>Raised on double click or Enter over an item.</summary>
    public event EventHandler? ItemActivated;

    public SearchList(string placeholder, Func<T, string> display, Func<T, string, bool> matches)
    {
        _display = display;
        _matches = matches;

        _box.PlaceholderText = placeholder;
        _list.FormattingEnabled = true;
        _list.Format += (_, e) =>
        {
            if (e.ListItem is T item) e.Value = _display(item);
        };
        _list.SelectedIndexChanged += (_, _) => SelectedChanged?.Invoke(this, EventArgs.Empty);
        _list.DoubleClick += (_, _) =>
        {
            if (Selected is not null) ItemActivated?.Invoke(this, EventArgs.Empty);
        };
        _box.TextChanged += (_, _) => ApplyFilter();
        _box.KeyDown += OnBoxKeyDown;

        // The Fill control goes first so the search box docks above it.
        Controls.Add(_list);
        Controls.Add(_box);
    }

    public T? Selected => _list.SelectedItem as T;

    public void SetItems(IEnumerable<T> items)
    {
        _items = items.ToList();
        ApplyFilter();
    }

    public void ClearSearch()
    {
        _box.Clear();
        _list.ClearSelected();
    }

    private void ApplyFilter()
    {
        var text = _box.Text.Trim();
        var previous = Selected;
        var shown = text.Length == 0 ? _items : _items.Where(i => _matches(i, text)).ToList();

        _list.BeginUpdate();
        _list.Items.Clear();
        _list.Items.AddRange(shown.Cast<object>().ToArray());
        _list.EndUpdate();

        // Keep the previous choice selected while it still matches the text.
        if (previous is not null)
        {
            var index = _list.Items.IndexOf(previous);
            if (index >= 0) _list.SelectedIndex = index;
        }
    }

    private void OnBoxKeyDown(object? sender, KeyEventArgs e)
    {
        if (_list.Items.Count == 0) return;

        if (e.KeyCode == Keys.Down)
        {
            e.SuppressKeyPress = true;
            _list.Focus();
            if (_list.SelectedIndex < 0) _list.SelectedIndex = 0;
        }
        else if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            if (_list.SelectedIndex < 0) _list.SelectedIndex = 0;
            ItemActivated?.Invoke(this, EventArgs.Empty);
        }
    }
}
