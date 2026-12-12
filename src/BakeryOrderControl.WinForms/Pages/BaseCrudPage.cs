using BakeryOrderControl.WinForms.Services;

namespace BakeryOrderControl.WinForms.Pages;

/// <summary>
/// Abstract base page: it provides the search box, the grid, the editor panel and the New/Save/Delete buttons.
/// Customers and Products only implement the abstract methods (inheritance + abstraction).
/// </summary>
public abstract class BaseCrudPage<T> : UserControl where T : class, new()
{
    protected readonly ApiClient Api;

    private readonly DataGridView _grid = new();
    private readonly TextBox _search = new() { Width = 320 };
    private readonly FlowLayoutPanel _editor = new();
    private readonly Label _status = new();
    private T _current = new();

    protected BaseCrudPage(ApiClient api, string searchHint)
    {
        Api = api;
        DoubleBuffered = true;
        Padding = new Padding(18, 12, 18, 6);
        _search.PlaceholderText = searchHint;
        BuildLayout();

        Load += async (_, _) =>
        {
            BuildEditorFields();
            Theme.Apply(this);
            _status.ForeColor = Theme.Primary;
            _status.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            await RefreshAsync();
        };
    }

    // ----- Each child page decides these -----
    protected abstract Task<List<T>> LoadAsync(string? search);
    protected abstract Task SaveAsync(T item);
    protected abstract Task DeleteAsync(T item);
    protected abstract void BuildEditorFields();
    protected abstract void ShowItem(T item);
    protected abstract T ReadItem(T current);

    /// <summary>Optional: rename or hide columns after the grid is filled.</summary>
    protected virtual void CustomizeGrid(DataGridView grid) { }

    protected void AddField(string label, Control control)
    {
        // One small panel per field: the label on the left and the control on the right.
        var row = new Panel { Width = 300, Height = 46, Margin = new Padding(0, 0, 0, 4) };
        var caption = new Label { Text = label, AutoSize = true, Left = 0, Top = 12 };
        control.SetBounds(100, 8, 200, control.Height);
        row.Controls.Add(caption);
        row.Controls.Add(control);
        _editor.Controls.Add(row);
    }

    /// <summary>Adds a control that uses the whole width of the editor (for notes).</summary>
    protected void AddWide(Control control, int height)
    {
        control.Size = new Size(300, height);
        control.Margin = new Padding(0, 4, 0, 4);
        _editor.Controls.Add(control);
    }

    private void BuildLayout()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.MultiSelect = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.SelectionChanged += (_, _) => OnRowSelected();

        _editor.Dock = DockStyle.Right;
        _editor.Width = 340;
        _editor.Padding = new Padding(16);
        _editor.BackColor = Color.White;
        _editor.FlowDirection = FlowDirection.TopDown;
        _editor.WrapContents = false;
        _editor.Controls.Add(new Label
        {
            Text = "Details",
            Width = 300,
            Height = 36,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Theme.Primary,
            Tag = "keep"
        });

        var searchButton = new Button { Text = "Search", AutoSize = true };
        searchButton.Click += async (_, _) => await RefreshAsync();
        _search.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await RefreshAsync();
        };
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(0, 10, 0, 0) };
        top.Controls.AddRange(new Control[]
        {
            new Label { Text = "Search:", AutoSize = true, Margin = new Padding(3, 8, 6, 0) },
            _search,
            searchButton
        });

        var newButton = new Button { Text = "New", Width = 100 };
        var saveButton = new Button { Text = "Save", Width = 100 };
        var deleteButton = new Button { Text = "Delete", Width = 100, Tag = "danger" };
        newButton.Click += (_, _) => NewItem();
        saveButton.Click += async (_, _) => await SaveCurrentAsync();
        deleteButton.Click += async (_, _) => await DeleteCurrentAsync();
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, Padding = new Padding(0, 8, 0, 0) };
        bottom.Controls.AddRange(new Control[] { newButton, saveButton, deleteButton });

        _status.Dock = DockStyle.Bottom;
        _status.Height = 30;
        _status.TextAlign = ContentAlignment.MiddleLeft;

        // The Fill control goes first; the last control added ends up at the outer edge.
        Controls.Add(_grid);
        Controls.Add(_editor);
        Controls.Add(top);
        Controls.Add(bottom);
        Controls.Add(_status);
    }

    private async Task RefreshAsync()
    {
        try
        {
            var items = await LoadAsync(_search.Text.Trim());
            if (IsDisposed) return;
            _grid.DataSource = items;
            if (_grid.Columns["Id"] is { } idColumn) idColumn.FillWeight = 35;   // Id does not need much space
            CustomizeGrid(_grid);
            OnRowSelected();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void OnRowSelected()
    {
        if (_grid.CurrentRow?.DataBoundItem is T item)
        {
            _current = item;
            ShowItem(item);
        }
    }

    private void NewItem()
    {
        _grid.ClearSelection();
        _current = new T();
        ShowItem(_current);
        _status.Text = string.Empty;
    }

    private async Task SaveCurrentAsync()
    {
        try
        {
            await SaveAsync(ReadItem(_current));
            if (IsDisposed) return;
            await RefreshAsync();
            NewItem();
            _status.Text = "Saved successfully.";
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task DeleteCurrentAsync()
    {
        if (_grid.CurrentRow?.DataBoundItem is not T item)
        {
            MessageBox.Show("Select a row first.", "SweetTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show("Delete the selected record?", "SweetTrack", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            await DeleteAsync(item);
            if (IsDisposed) return;
            await RefreshAsync();
            NewItem();
            _status.Text = "Deleted successfully.";
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    protected void ShowError(Exception ex) =>
        MessageBox.Show(ex.Message, "SweetTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
