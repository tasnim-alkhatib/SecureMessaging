namespace SecureMessaging;

internal sealed class ComparisonForm : Form
{
    private const int BenchmarkSize = 16 * 1024 * 1024;

    private static readonly (string Feature, string Aes, string Des)[] Rows =
    [
        ("Key size", "128 / 192 / 256 bits (256 used here)", "56 bits (64 with parity)"),
        ("Block size", "128 bits", "64 bits"),
        ("Structure", "Substitution-permutation network", "Feistel network"),
        ("Rounds", "10 / 12 / 14", "16"),
        ("Published", "2001 (Rijndael, NIST standard)", "1977 (NIST standard)"),
        ("Security", "Strong, no practical attack known", "Weak, brute-forced in hours"),
        ("Speed", "Fast, hardware support (AES-NI)", "Slower, especially in software"),
        ("Status", "Current standard", "Withdrawn by NIST in 2005"),
        ("Recommended use", "Any modern application", "Legacy systems and education only")
    ];

    private readonly Button _benchmark = Theme.CreateButton("Run Speed Test");
    private readonly Label _result = new()
    {
        Text = "Encrypts 16 MB of data with each algorithm.",
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        ForeColor = Theme.TextPrimary,
        Font = Theme.ButtonFont,
        Margin = new Padding(0, 12, 0, 0)
    };

    public ComparisonForm()
    {
        Theme.Apply(this, "DES vs AES", new Size(860, 680));
        _benchmark.Margin = new Padding(0, 12, 12, 0);
        _benchmark.Click += BenchmarkButton_Click;

        var benchmarkRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = Padding.Empty };
        benchmarkRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
        benchmarkRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
        benchmarkRow.Controls.Add(_benchmark, 0, 0);
        benchmarkRow.Controls.Add(_result, 1, 0);

        TableLayoutPanel root = Theme.CreateRoot(this);
        Theme.AddRow(root, Theme.CreateHeader("DES vs AES", "Side-by-side comparison of the two algorithms"), 90);
        Theme.AddRow(root, CreateGrid());
        Theme.AddRow(root, benchmarkRow, 64);
        Theme.AddRow(root, Theme.CreateLabel("DES is insecure today. Use AES for any real application.",
            ContentAlignment.MiddleLeft), 32);
    }

    private static DataGridView CreateGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 40,
            EnableHeadersVisualStyles = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Theme.Background,
            GridColor = Theme.Border,
            Margin = Padding.Empty
        };

        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Theme.Surface,
            ForeColor = Theme.TextPrimary,
            SelectionBackColor = Theme.Surface,
            Font = Theme.CaptionFont,
            Padding = new Padding(10, 0, 0, 0)
        };

        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Theme.Background,
            ForeColor = Theme.TextPrimary,
            SelectionBackColor = Theme.Background,
            SelectionForeColor = Theme.TextPrimary,
            Padding = new Padding(10, 8, 10, 8),
            WrapMode = DataGridViewTriState.True
        };

        grid.Columns.Add("feature", "Feature");
        grid.Columns.Add("aes", "AES");
        grid.Columns.Add("des", "DES");
        grid.Columns[0].FillWeight = 22;
        grid.Columns[1].FillWeight = 39;
        grid.Columns[2].FillWeight = 39;

        foreach (var (feature, aes, des) in Rows)
            grid.Rows.Add(feature, aes, des);

        grid.ClearSelection();
        return grid;
    }

    private async void BenchmarkButton_Click(object? sender, EventArgs e)
    {
        _benchmark.Enabled = false;
        _result.Text = "Running...";

        long aes = await Task.Run(() => CryptoService.Benchmark(CipherAlgorithm.AES, BenchmarkSize));
        long des = await Task.Run(() => CryptoService.Benchmark(CipherAlgorithm.DES, BenchmarkSize));

        _result.Text = $"16 MB   |   AES: {aes} ms   |   DES: {des} ms";
        _benchmark.Enabled = true;
    }
}
