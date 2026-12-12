using System.Drawing.Drawing2D;
using System.Reflection;

namespace BakeryOrderControl.WinForms;

/// <summary>Colors, fonts and pictures of the application. Every page calls Theme.Apply once.</summary>
public static class Theme
{
    public static readonly Color Primary = Color.FromArgb(190, 70, 110);      // raspberry
    public static readonly Color Dark = Color.FromArgb(84, 52, 38);           // chocolate
    public static readonly Color Background = Color.FromArgb(255, 249, 242);  // cream
    public static readonly Color Danger = Color.FromArgb(170, 60, 60);
    public static readonly Color Neutral = Color.FromArgb(125, 105, 95);
    public static readonly Color Selection = Color.FromArgb(250, 220, 228);
    public static readonly Color Success = Color.FromArgb(40, 140, 80);
    public static readonly Color Warning = Color.FromArgb(200, 130, 20);
    public static readonly Color DisabledButton = Color.FromArgb(205, 195, 190);

    private static Image? _banner;
    private static Image? _logo;
    private static bool _imagesLoaded;

    /// <summary>Picture behind the title bar. Replace Assets/banner.png to change it.</summary>
    public static Image? Banner { get { LoadImages(); return _banner; } }

    /// <summary>Small picture of the side menu. Replace Assets/logo.png to change it.</summary>
    public static Image? Logo { get { LoadImages(); return _logo; } }

    private static void LoadImages()
    {
        if (_imagesLoaded) return;
        _imagesLoaded = true;
        _banner = LoadImage("banner");
        _logo = LoadImage("logo");
    }

    private static Image? LoadImage(string name)
    {
        foreach (var extension in new[] { ".png", ".jpg", ".jpeg" })
        {
            try
            {
                var path = Path.Combine(AppContext.BaseDirectory, "Assets", name + extension);
                if (!File.Exists(path)) continue;
                using var stream = File.OpenRead(path);
                using var image = Image.FromStream(stream);
                return new Bitmap(image);          // a copy, so the file is not locked
            }
            catch
            {
                // a broken picture must never stop the program: colors are used instead
            }
        }
        return null;
    }

    /// <summary>Paints a form or a page and every control inside it.</summary>
    public static void Apply(Control root)
    {
        root.BackColor = Background;
        root.Font = new Font("Segoe UI", 10F);
        Style(root);
    }

    /// <summary>A white panel used as a card.</summary>
    public static Panel Card() => new()
    {
        Dock = DockStyle.Fill,
        BackColor = Color.White,
        Margin = new Padding(6),
        Padding = new Padding(14)
    };

    public static Label CardTitle(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Top,
        Height = 38,
        Font = new Font("Segoe UI", 13F, FontStyle.Bold),
        ForeColor = Primary,
        Tag = "keep"
    };

    private static void Style(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            switch (control)
            {
                case Button button:
                    StyleButton(button);
                    break;
                case DataGridView grid:
                    StyleGrid(grid);
                    break;
                case ListBox list:
                    list.BackColor = Color.White;
                    list.ForeColor = Dark;
                    break;
                case Label label when label.Tag as string != "keep":
                    label.ForeColor = Dark;
                    break;
            }

            Style(control);
        }
    }

    public static void StyleButton(Button button)
    {
        var color = (button.Tag as string) switch
        {
            "danger" => Danger,
            "neutral" => Neutral,
            _ => Primary
        };

        button.BackColor = button.Enabled ? color : DisabledButton;
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.25f);
        button.Cursor = Cursors.Hand;
        button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        button.MinimumSize = new Size(90, 34);
        button.UseVisualStyleBackColor = false;

        // A disabled button turns gray, so it is clear that it cannot be used right now.
        button.EnabledChanged += (_, _) => button.BackColor = button.Enabled ? color : DisabledButton;
    }

    private static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(240, 228, 222);
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Primary;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        grid.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 30;
        grid.RowHeadersVisible = false;
        grid.DefaultCellStyle.ForeColor = Dark;
        grid.DefaultCellStyle.SelectionBackColor = Selection;
        grid.DefaultCellStyle.SelectionForeColor = Dark;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 246, 240);

        // Double buffering makes scrolling the grid smooth.
        typeof(DataGridView)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(grid, true);
    }
}

/// <summary>Title bar with a picture behind the text (the picture is cropped to fill the bar).</summary>
public class HeaderPanel : Panel
{
    private string _title;
    private string _subtitle;

    // Not a design-time property: it is only set from code (avoids warning WFO1000).
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool ShowLogo { get; set; } = true;

    public HeaderPanel(string title, string subtitle, int height)
    {
        _title = title;
        _subtitle = subtitle;
        Height = height;
        Dock = DockStyle.Top;
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    public void SetText(string title, string subtitle)
    {
        _title = title;
        _subtitle = subtitle;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var area = ClientRectangle;
        if (area.Width <= 0 || area.Height <= 0) return;

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var banner = Theme.Banner;
        if (banner is not null)
        {
            // "Cover" scaling: fill the bar and crop what does not fit.
            var scale = Math.Max((float)area.Width / banner.Width, (float)area.Height / banner.Height);
            var w = banner.Width * scale;
            var h = banner.Height * scale;
            g.DrawImage(banner, (area.Width - w) / 2, (area.Height - h) / 2, w, h);
        }
        else
        {
            using var gradient = new LinearGradientBrush(area, Theme.Dark, Theme.Primary, LinearGradientMode.Horizontal);
            g.FillRectangle(gradient, area);
        }

        // A translucent layer keeps the white text readable over any picture.
        using (var overlay = new SolidBrush(Color.FromArgb(95, Theme.Dark)))
            g.FillRectangle(overlay, area);

        var titlePoints = Math.Min(30F, Height * 0.26F);
        using var titleFont = new Font("Segoe UI", titlePoints, FontStyle.Bold);
        using var subtitleFont = new Font("Segoe UI", Math.Max(10F, titlePoints * 0.45F));

        var x = 28f;
        var logo = Theme.Logo;
        if (ShowLogo && logo is not null)
        {
            var size = Height - 28;
            g.DrawImage(logo, x, 14, size, size);
            x += size + 16;
        }

        var titleSize = g.MeasureString(_title, titleFont);
        var subtitleSize = string.IsNullOrEmpty(_subtitle) ? SizeF.Empty : g.MeasureString(_subtitle, subtitleFont);
        var y = (Height - (titleSize.Height + subtitleSize.Height)) / 2;

        DrawShadowText(g, _title, titleFont, x, y);
        if (!string.IsNullOrEmpty(_subtitle))
            DrawShadowText(g, _subtitle, subtitleFont, x + 2, y + titleSize.Height - 4);
    }

    private static void DrawShadowText(Graphics g, string text, Font font, float x, float y)
    {
        using var shadow = new SolidBrush(Color.FromArgb(120, 0, 0, 0));
        g.DrawString(text, font, shadow, x + 2, y + 2);
        g.DrawString(text, font, Brushes.White, x, y);
    }
}
