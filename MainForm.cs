namespace SecureMessaging;

// Launcher window: opens the Receiver, Sender and comparison windows
internal sealed class MainForm : Form
{
    public MainForm()
    {
        Theme.Apply(this, "Secure Messaging System", new Size(860, 420));

        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        TableLayoutPanel root = Theme.CreateRoot(this);
        Theme.AddRow(root, Theme.CreateHeader("Secure Messaging System", "AES / DES encrypted messaging over TCP"), 90);
        Theme.AddRow(root, CreateCards());
        Theme.AddRow(root, Theme.CreateLabel("Tip: start the Receiver first, then the Sender. Both must use the same secret key.",
            ContentAlignment.MiddleLeft), 40);
    }

    private static TableLayoutPanel CreateCards()
    {
        var cards = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            Margin = Padding.Empty
        };

        for (int i = 0; i < 3; i++)
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));

        cards.Controls.Add(CreateCard(
            "Receiver (Server)", "Listens for encrypted messages and decrypts them",
            Theme.Success, () => new ReceiverForm().Show()), 0, 0);

        cards.Controls.Add(CreateCard(
            "Sender (Client)", "Encrypts a message and sends it to the Receiver",
            Theme.Accent, () => new SenderForm().Show()), 1, 0);

        cards.Controls.Add(CreateCard(
            "DES vs AES", "Compare both algorithms and run a speed test",
            Theme.Border, () => new ComparisonForm().Show()), 2, 0);

        return cards;
    }

    private static Button CreateCard(string title, string description, Color color, Action open)
    {
        Button card = Theme.CreateButton(title + Environment.NewLine + Environment.NewLine + description, color);
        card.Margin = new Padding(0, 0, 12, 0);
        card.Padding = new Padding(12);
        card.Font = new Font("Segoe UI Semibold", 12f);
        card.Click += (_, _) => open();
        return card;
    }
}
