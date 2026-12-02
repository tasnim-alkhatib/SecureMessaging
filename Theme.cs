using System.Runtime.InteropServices;

namespace SecureMessaging;

// Shared colors, fonts and control factories for a consistent dark UI
internal static class Theme
{
    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hWnd, string subAppName, string? subIdList);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hWnd, int attribute, ref int value, int size);

    private static void UseDarkTheme(Control control, string theme)
    {
        control.HandleCreated += (_, _) => SetWindowTheme(control.Handle, theme, null);
    }
    public static readonly Color Background = ColorTranslator.FromHtml("#0F172A");
    public static readonly Color Surface = ColorTranslator.FromHtml("#1E293B");
    public static readonly Color Border = ColorTranslator.FromHtml("#334155");
    public static readonly Color Accent = ColorTranslator.FromHtml("#6366F1");
    public static readonly Color Success = ColorTranslator.FromHtml("#16A34A");
    public static readonly Color Danger = ColorTranslator.FromHtml("#DC2626");
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#E2E8F0");
    public static readonly Color TextMuted = ColorTranslator.FromHtml("#94A3B8");
    public static readonly Color StatusOk = ColorTranslator.FromHtml("#4ADE80");
    public static readonly Color StatusError = ColorTranslator.FromHtml("#F87171");

    public static readonly Font BodyFont = new("Segoe UI", 10f);
    public static readonly Font CaptionFont = new("Segoe UI Semibold", 9.5f);
    public static readonly Font HeaderFont = new("Segoe UI Semibold", 20f);
    public static readonly Font ButtonFont = new("Segoe UI Semibold", 10.5f);
    public static readonly Font MonoFont = new("Consolas", 10.5f);

    public static void Apply(Form form, string title, Size clientSize)
    {
        form.Text = title;
        form.ClientSize = clientSize;
        form.MinimumSize = form.Size;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.BackColor = Background;
        form.ForeColor = TextPrimary;
        form.Font = BodyFont;
        form.HandleCreated += (_, _) =>
        {
            int enabled = 1;
            DwmSetWindowAttribute(form.Handle, 20, ref enabled, sizeof(int)); // dark title bar
        };
    }

    public static TableLayoutPanel CreateRoot(Form form)
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            Padding = new Padding(24),
            BackColor = Background
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        form.Controls.Add(root);
        return root;
    }

    // Height of 0 means "fill the remaining space"
    public static void AddRow(TableLayoutPanel table, Control control, float height = 0)
    {
        table.RowStyles.Add(height > 0
            ? new RowStyle(SizeType.Absolute, height)
            : new RowStyle(SizeType.Percent, 100));
        table.Controls.Add(control, 0, table.RowStyles.Count - 1);
    }

    // A table with a caption row and an input row, one column per width (in percent)
    public static TableLayoutPanel CreateFieldRow(params float[] columnWidths)
    {
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = columnWidths.Length,
            RowCount = 2,
            Margin = Padding.Empty
        };

        foreach (float width in columnWidths)
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));

        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        return table;
    }

    public static void AddField(TableLayoutPanel table, int column, string caption, Control input)
    {
        var margin = new Padding(0, 0, column == table.ColumnCount - 1 ? 0 : 12, 0);
        Label label = CreateLabel(caption, ContentAlignment.MiddleLeft);

        label.Margin = margin;
        input.Margin = margin;

        table.Controls.Add(label, column, 0);
        table.Controls.Add(input, column, 1);
    }

    public static Control CreateHeader(string title, string subtitle)
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Margin = Padding.Empty
        };

        panel.Controls.Add(new Label
        {
            Text = title,
            Font = HeaderFont,
            ForeColor = TextPrimary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 2)
        });

        panel.Controls.Add(new Label
        {
            Text = subtitle,
            Font = BodyFont,
            ForeColor = TextMuted,
            AutoSize = true,
            Margin = new Padding(3, 0, 0, 0)
        });

        return panel;
    }

    public static Label CreateLabel(string text, ContentAlignment alignment = ContentAlignment.BottomLeft)
    {
        return new Label
        {
            Text = text,
            Dock = DockStyle.Fill,
            TextAlign = alignment,
            ForeColor = TextMuted,
            Font = CaptionFont,
            Margin = new Padding(0, 0, 0, 6)
        };
    }

    public static void SetStatus(Label label, string text, Color color)
    {
        label.Text = text;
        label.ForeColor = color;
    }

    public static TextBox CreateTextBox(bool multiline = false, bool readOnly = false)
    {
        var box = new TextBox
        {
            BorderStyle = BorderStyle.None,
            BackColor = Surface,
            ForeColor = TextPrimary,
            Font = multiline ? MonoFont : BodyFont,
            Multiline = multiline,
            ReadOnly = readOnly,
            ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None
        };

        UseDarkTheme(box, "DarkMode_Explorer");
        return box;
    }

    public static ComboBox CreateComboBox()
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Standard,
            BackColor = Surface,
            ForeColor = TextPrimary,
            Font = BodyFont
        };

        UseDarkTheme(combo, "DarkMode_CFD");
        return combo;
    }
    
    // Puts an input inside a padded panel so it looks like a flat rounded-style field
    public static Panel Wrap(Control input)
    {
        var host = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Surface,
            Padding = new Padding(10),
            Margin = Padding.Empty
        };

        if (input is TextBox { Multiline: true })
        {
            input.Dock = DockStyle.Fill;
        }
        else
        {
            // Keep single-line inputs centered vertically
            host.Resize += (_, _) =>
            {
                input.Left = 10;
                input.Width = host.Width - 20;
                input.Top = (host.Height - input.Height) / 2;
            };
        }

        host.Controls.Add(input);
        return host;
    }

    public static Button CreateButton(string text, Color? color = null)
    {
        var button = new Button
        {
            Text = text,
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            Font = ButtonFont,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Margin = Padding.Empty
        };

        button.FlatAppearance.BorderSize = 0;
        SetButtonColor(button, color ?? Accent);
        return button;
    }

    public static void SetButtonColor(Button button, Color color)
    {
        button.BackColor = color;
        button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.15f);
        button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(color, 0.1f);
    }
}
