using System.Net.Sockets;

namespace SecureMessaging;

internal sealed class SenderForm : Form
{
    private readonly TextBox _host = Theme.CreateTextBox();
    private readonly TextBox _port = Theme.CreateTextBox();
    private readonly TextBox _key = Theme.CreateTextBox();
    private readonly ComboBox _algorithm = Theme.CreateComboBox();
    private readonly TextBox _message = Theme.CreateTextBox(multiline: true);
    private readonly TextBox _encrypted = Theme.CreateTextBox(multiline: true, readOnly: true);
    private readonly Button _send = Theme.CreateButton("Encrypt && Send");
    private readonly Label _status = Theme.CreateLabel("Ready.", ContentAlignment.MiddleLeft);

    public SenderForm()
    {
        Theme.Apply(this, "Sender (Client)", new Size(760, 720));

        _host.Text = "127.0.0.1";
        _port.Text = "5000";
        _key.Text = "SecretKey123";
        _algorithm.DataSource = Enum.GetValues<CipherAlgorithm>();
        _send.Margin = new Padding(0, 12, 0, 0);
        _send.Click += SendButton_Click;

        TableLayoutPanel settings = Theme.CreateFieldRow(36, 14, 20, 30);
        Theme.AddField(settings, 0, "Receiver Host", Theme.Wrap(_host));
        Theme.AddField(settings, 1, "Port", Theme.Wrap(_port));
        Theme.AddField(settings, 2, "Algorithm", Theme.Wrap(_algorithm));
        Theme.AddField(settings, 3, "Secret Key", Theme.Wrap(_key));

        TableLayoutPanel root = Theme.CreateRoot(this);
        Theme.AddRow(root, Theme.CreateHeader("Sender", "Type a message, encrypt it and send it over TCP"), 90);
        Theme.AddRow(root, settings, 76);
        Theme.AddRow(root, Theme.CreateLabel("Original Message"), 36);
        Theme.AddRow(root, Theme.Wrap(_message));
        Theme.AddRow(root, _send, 60);
        Theme.AddRow(root, Theme.CreateLabel("Encrypted Message (Base64)"), 36);
        Theme.AddRow(root, Theme.Wrap(_encrypted));
        Theme.AddRow(root, _status, 36);
    }

    private async void SendButton_Click(object? sender, EventArgs e)
    {
        string message = _message.Text.Trim();

        if (message.Length == 0 || _key.Text.Length == 0)
        {
            Theme.SetStatus(_status, "Enter a message and a secret key.", Theme.StatusError);
            return;
        }

        if (!int.TryParse(_port.Text, out int port) || port is < 1 or > 65535)
        {
            Theme.SetStatus(_status, "Enter a valid port (1-65535).", Theme.StatusError);
            return;
        }

        var algorithm = (CipherAlgorithm)_algorithm.SelectedItem!;
        _send.Enabled = false;

        try
        {
            byte[] payload = CryptoService.Encrypt(message, algorithm, _key.Text);
            _encrypted.Text = Convert.ToBase64String(payload);

            using var client = new TcpClient();
            await client.ConnectAsync(_host.Text.Trim(), port);
            await MessageProtocol.SendAsync(client.GetStream(), new Packet(algorithm, payload));

            Theme.SetStatus(_status, $"Message sent using {algorithm} at {DateTime.Now:T}.", Theme.StatusOk);
        }
        catch (Exception ex)
        {
            Theme.SetStatus(_status, $"Send failed: {ex.Message}", Theme.StatusError);
        }
        finally
        {
            _send.Enabled = true;
        }
    }
}
