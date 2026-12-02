using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;

namespace SecureMessaging;

internal sealed class ReceiverForm : Form
{
    private readonly TextBox _port = Theme.CreateTextBox();
    private readonly TextBox _key = Theme.CreateTextBox();
    private readonly Button _toggle = Theme.CreateButton("Start Server", Theme.Success);
    private readonly Label _encryptedCaption = Theme.CreateLabel("Received Message (Encrypted)");
    private readonly TextBox _encrypted = Theme.CreateTextBox(multiline: true, readOnly: true);
    private readonly TextBox _decrypted = Theme.CreateTextBox(multiline: true, readOnly: true);
    private readonly Label _status = Theme.CreateLabel("Server is stopped.", ContentAlignment.MiddleLeft);

    private TcpListener? _listener;
    private CancellationTokenSource? _cts;

    public ReceiverForm()
    {
        Theme.Apply(this, "Receiver (Server)", new Size(760, 720));

        _port.Text = "5000";
        _key.Text = "SecretKey123";
        _toggle.Click += (_, _) => ToggleServer();

        TableLayoutPanel settings = Theme.CreateFieldRow(20, 50, 30);
        Theme.AddField(settings, 0, "Port", Theme.Wrap(_port));
        Theme.AddField(settings, 1, "Secret Key", Theme.Wrap(_key));
        Theme.AddField(settings, 2, string.Empty, _toggle);

        TableLayoutPanel root = Theme.CreateRoot(this);
        Theme.AddRow(root, Theme.CreateHeader("Receiver", "Listens for encrypted messages and decrypts them"), 90);
        Theme.AddRow(root, settings, 76);
        Theme.AddRow(root, _encryptedCaption, 36);
        Theme.AddRow(root, Theme.Wrap(_encrypted));
        Theme.AddRow(root, Theme.CreateLabel("Decrypted Message"), 36);
        Theme.AddRow(root, Theme.Wrap(_decrypted));
        Theme.AddRow(root, _status, 36);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        StopServer();
        base.OnFormClosing(e);
    }

    private void ToggleServer()
    {
        if (_listener is null)
            StartServer();
        else
            StopServer();
    }

    private void StartServer()
    {
        if (!int.TryParse(_port.Text, out int port) || port is < 1 or > 65535)
        {
            Theme.SetStatus(_status, "Enter a valid port (1-65535).", Theme.StatusError);
            return;
        }

        try
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
        }
        catch (SocketException ex)
        {
            _listener = null;
            Theme.SetStatus(_status, $"Cannot start server: {ex.Message}", Theme.StatusError);
            return;
        }

        _cts = new CancellationTokenSource();
        _ = AcceptClientsAsync(_listener, _cts.Token);

        _toggle.Text = "Stop Server";
        Theme.SetButtonColor(_toggle, Theme.Danger);
        _port.ReadOnly = true;
        Theme.SetStatus(_status, $"Listening on port {port}...", Theme.StatusOk);
    }

    private void StopServer()
    {
        if (_listener is null) return;

        _cts?.Cancel();
        _listener.Stop();
        _listener = null;
        _cts = null;

        _toggle.Text = "Start Server";
        Theme.SetButtonColor(_toggle, Theme.Success);
        _port.ReadOnly = false;
        Theme.SetStatus(_status, "Server is stopped.", Theme.TextMuted);
    }

    private async Task AcceptClientsAsync(TcpListener listener, CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                TcpClient client = await listener.AcceptTcpClientAsync(token);
                _ = HandleClientAsync(client);
            }
        }
        catch (Exception ex) when (ex is OperationCanceledException or ObjectDisposedException or SocketException)
        {
            // Server was stopped
        }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        using (client)
        {
            try
            {
                Packet packet = await MessageProtocol.ReceiveAsync(client.GetStream());

                _encryptedCaption.Text = $"Received Message (Encrypted with {packet.Algorithm})";
                _encrypted.Text = Convert.ToBase64String(packet.Payload);
                _decrypted.Text = CryptoService.Decrypt(packet.Payload, packet.Algorithm, _key.Text);

                Theme.SetStatus(_status, $"Message received at {DateTime.Now:T}.", Theme.StatusOk);
            }
            catch (CryptographicException)
            {
                _decrypted.Text = string.Empty;
                Theme.SetStatus(_status, "Decryption failed. Make sure both sides use the same secret key.", Theme.StatusError);
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException)
            {
                Theme.SetStatus(_status, $"Invalid data received: {ex.Message}", Theme.StatusError);
            }
        }
    }
}
