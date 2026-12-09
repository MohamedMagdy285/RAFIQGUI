using System.Net.Sockets;
using RAFIQ.Core.Interfaces;
using RAFIQ.Core.Network;
using RAFIQ.Desktop.Theme;
using RAFIQ.Services.Network;

namespace RAFIQ.Desktop.UserControls;

public class TcpNotificationsControl : UserControl
{
    private readonly IAuthManager _authManager;
    private readonly RafiqTcpClient _tcpClient;

    private readonly AntdUI.Input _txtHost;
    private readonly AntdUI.Input _txtPort;
    private readonly AntdUI.Button _btnConnect;
    private readonly AntdUI.Button _btnDisconnect;
    private readonly AntdUI.Tag _tagStatus;
    private readonly AntdUI.Label _lblEndpoint;

    private readonly AntdUI.Input _txtMessage;
    private readonly AntdUI.Button _btnSend;

    private readonly TextBox _txtMessages;
    private readonly TextBox _txtLogs;

    public TcpNotificationsControl(RafiqTcpClient tcpClient, IAuthManager authManager)
    {
        _tcpClient = tcpClient ?? throw new ArgumentNullException(nameof(tcpClient));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));

        Dock = DockStyle.Fill;
        BackColor = RafiqTheme.Surface;

        // 1. Connection Bar Card
        var connCard = RafiqTheme.CreateCardPanel(RafiqTheme.Canvas, RafiqTheme.CardRadius);
        connCard.Dock = DockStyle.Top;
        connCard.Height = 92;
        connCard.Padding = new Padding(14, 10, 14, 10);

        connCard.Controls.Add(MakeLabel("Server IP", 14, 8, 130));
        _txtHost = new AntdUI.Input
        {
            Location = new Point(14, 30),
            Size = new Size(150, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "127.0.0.1"
        };
        connCard.Controls.Add(_txtHost);

        connCard.Controls.Add(MakeLabel("Port", 174, 8, 70));
        _txtPort = new AntdUI.Input
        {
            Location = new Point(174, 30),
            Size = new Size(80, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "9000"
        };
        connCard.Controls.Add(_txtPort);

        _btnConnect = new AntdUI.Button
        {
            Location = new Point(266, 30),
            Size = new Size(104, 34),
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Connect",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Primary
        };
        _btnConnect.Click += OnConnectClicked;
        connCard.Controls.Add(_btnConnect);

        _btnDisconnect = new AntdUI.Button
        {
            Location = new Point(378, 30),
            Size = new Size(108, 34),
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Disconnect",
            Cursor = Cursors.Hand,
            Enabled = false,
            Type = AntdUI.TTypeMini.Error
        };
        _btnDisconnect.Click += OnDisconnectClicked;
        connCard.Controls.Add(_btnDisconnect);

        _tagStatus = new AntdUI.Tag
        {
            Location = new Point(500, 32),
            Size = new Size(108, 28),
            Font = RafiqTheme.CaptionFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Disconnected",
            Type = AntdUI.TTypeMini.Default
        };
        connCard.Controls.Add(_tagStatus);

        _lblEndpoint = new AntdUI.Label
        {
            Location = new Point(14, 68),
            Size = new Size(580, 18),
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.CaptionFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Endpoint: Not connected"
        };
        connCard.Controls.Add(_lblEndpoint);

        // 2. Send Message Bar
        var sendBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 54,
            BackColor = RafiqTheme.Surface,
            Padding = new Padding(0, 10, 0, 10)
        };
        _txtMessage = new AntdUI.Input
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "Type a message to send to the RAFIQ server...",
            Enabled = false
        };
        _btnSend = new AntdUI.Button
        {
            Dock = DockStyle.Right,
            Width = 110,
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Send",
            Cursor = Cursors.Hand,
            Enabled = false,
            Margin = new Padding(10, 0, 0, 0),
            Type = AntdUI.TTypeMini.Success
        };
        _btnSend.Click += OnSendClicked;

        var sendSpacer = new Panel { Dock = DockStyle.Right, Width = 10, BackColor = RafiqTheme.Surface };
        sendBar.Controls.Add(_txtMessage);
        sendBar.Controls.Add(sendSpacer);
        sendBar.Controls.Add(_btnSend);

        // 3. Split Received Notifications & Activity Logs
        var split = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = RafiqTheme.Surface,
            Margin = Padding.Empty
        };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var msgCard = RafiqTheme.CreateCardPanel(RafiqTheme.Canvas, RafiqTheme.CardRadius);
        msgCard.Dock = DockStyle.Fill;
        msgCard.Padding = new Padding(12);
        msgCard.Margin = new Padding(0, 0, 10, 0);

        var lblMessagesHeader = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 26,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.SectionTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Notifications & Messages"
        };
        _txtMessages = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.FixedSingle,
            Font = RafiqTheme.BodyFont,
            BackColor = RafiqTheme.Surface,
            ForeColor = RafiqTheme.TextPrimary
        };
        msgCard.Controls.Add(_txtMessages);
        msgCard.Controls.Add(lblMessagesHeader);

        var logsCard = RafiqTheme.CreateCardPanel(RafiqTheme.Canvas, RafiqTheme.CardRadius);
        logsCard.Dock = DockStyle.Fill;
        logsCard.Padding = new Padding(12);

        var lblLogsHeader = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 26,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.SectionTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Activity Logs"
        };
        _txtLogs = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 9F),
            BackColor = RafiqTheme.Surface,
            ForeColor = RafiqTheme.TextSecondary
        };
        logsCard.Controls.Add(_txtLogs);
        logsCard.Controls.Add(lblLogsHeader);

        split.Controls.Add(msgCard, 0, 0);
        split.Controls.Add(logsCard, 1, 0);

        Controls.Add(split);
        Controls.Add(sendBar);
        Controls.Add(connCard);

        _tcpClient.MessageReceived += OnMessageReceived;
        _tcpClient.ConnectionStateChanged += OnConnectionStateChanged;
        _tcpClient.LogGenerated += OnLogGenerated;
    }

    private async void OnConnectClicked(object? sender, EventArgs e)
    {
        var host = _txtHost.Text.Trim();
        if (string.IsNullOrWhiteSpace(host))
        {
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Validation: Server IP is required.");
            return;
        }

        if (!int.TryParse(_txtPort.Text.Trim(), out var port) || port < 1 || port > 65535)
        {
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Validation: Port must be between 1 and 65535.");
            return;
        }

        _btnConnect.Enabled = false;
        _btnConnect.Loading = true;
        _txtHost.Enabled = false;
        _txtPort.Enabled = false;

        try
        {
            var senderName = _authManager.CurrentUser?.UserName ?? "RAFIQ User";
            await _tcpClient.ConnectAsync(host, port, senderName);
        }
        catch (SocketException ex)
        {
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Unable to connect ({ex.SocketErrorCode}): {ex.Message}");
            UpdateConnectionUi(false, string.Empty);
        }
        catch (Exception ex)
        {
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Connection error: {ex.Message}");
            UpdateConnectionUi(false, string.Empty);
        }
        finally
        {
            if (!IsDisposed)
                _btnConnect.Loading = false;
        }
    }

    private async void OnDisconnectClicked(object? sender, EventArgs e)
    {
        _btnDisconnect.Enabled = false;
        await _tcpClient.DisconnectAsync();
    }

    private async void OnSendClicked(object? sender, EventArgs e)
    {
        var text = _txtMessage.Text.Trim();
        if (string.IsNullOrWhiteSpace(text))
            return;

        _btnSend.Enabled = false;
        try
        {
            var senderName = _authManager.CurrentUser?.UserName ?? "RAFIQ User";
            await _tcpClient.SendMessageAsync(senderName, text);
            AppendMessage($"[{DateTime.Now:HH:mm:ss}] [You] {text}");
            _txtMessage.Text = string.Empty;
        }
        catch (Exception ex) when (ex is IOException or SocketException or InvalidOperationException)
        {
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Send failed: {ex.Message}");
        }
        finally
        {
            if (!IsDisposed && _tcpClient.IsConnected)
                _btnSend.Enabled = true;
        }
    }

    private void OnMessageReceived(object? sender, TcpNotificationMessage msg)
    {
        MarshalToUi(() =>
        {
            var time = msg.TimestampUtc.ToLocalTime().ToString("HH:mm:ss");
            AppendMessage($"[{time}] [{msg.Category}] {msg.Title} — {msg.Body} (from {msg.Sender})");
        });
    }

    private void OnConnectionStateChanged(object? sender, (bool IsConnected, string Endpoint) state)
        => MarshalToUi(() => UpdateConnectionUi(state.IsConnected, state.Endpoint));

    private void OnLogGenerated(object? sender, string entry)
        => MarshalToUi(() => AppendLog(entry));

    private void UpdateConnectionUi(bool connected, string endpoint)
    {
        _btnConnect.Enabled = !connected;
        _txtHost.Enabled = !connected;
        _txtPort.Enabled = !connected;
        _btnDisconnect.Enabled = connected;
        _txtMessage.Enabled = connected;
        _btnSend.Enabled = connected;
        _tagStatus.Text = connected ? "Connected" : "Disconnected";
        _tagStatus.Type = connected ? AntdUI.TTypeMini.Success : AntdUI.TTypeMini.Default;
        _lblEndpoint.Text = connected ? $"Endpoint: {endpoint}" : "Endpoint: Not connected";
    }

    private void AppendMessage(string line) => _txtMessages.AppendText(line + Environment.NewLine);
    private void AppendLog(string line) => _txtLogs.AppendText(line + Environment.NewLine);

    private void MarshalToUi(Action action)
    {
        if (IsDisposed || Disposing || !IsHandleCreated)
            return;

        if (InvokeRequired)
            BeginInvoke(action);
        else
            action();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _tcpClient.MessageReceived -= OnMessageReceived;
            _tcpClient.ConnectionStateChanged -= OnConnectionStateChanged;
            _tcpClient.LogGenerated -= OnLogGenerated;
            _tcpClient.Dispose();
        }
        base.Dispose(disposing);
    }

    private static AntdUI.Label MakeLabel(string text, int x, int y, int width) => new()
    {
        Location = new Point(x, y),
        Size = new Size(width, 20),
        BackColor = RafiqTheme.Canvas,
        Font = RafiqTheme.BodyBoldFont,
        ForeColor = RafiqTheme.TextPrimary,
        Text = text
    };
}
