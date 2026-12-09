using System.Net;
using System.Net.Sockets;
using RAFIQ.Core.Network;

namespace RAFIQ.NetworkServer;

public class ServerMainForm : Form
{
    private static readonly Color CanvasColor = Color.FromArgb(248, 250, 252);
    private static readonly Color SurfaceColor = Color.White;
    private static readonly Color BorderColor = Color.FromArgb(226, 232, 240);
    private static readonly Color TextPrimary = Color.FromArgb(30, 41, 59);
    private static readonly Color TextSecondary = Color.FromArgb(100, 116, 139);
    private static readonly Color PrimaryBlue = Color.FromArgb(30, 64, 175);
    private static readonly Color ErrorRed = Color.FromArgb(220, 38, 38);

    private static readonly Font TitleFont = new("Segoe UI", 16F, FontStyle.Bold);
    private static readonly Font SectionFont = new("Segoe UI", 10.5F, FontStyle.Bold);
    private static readonly Font BodyFont = new("Segoe UI", 9.5F);
    private static readonly Font BodyBoldFont = new("Segoe UI", 9.5F, FontStyle.Bold);

    private readonly RafiqTcpServer _server = new();

    private readonly AntdUI.Input _txtIp;
    private readonly AntdUI.Input _txtPort;
    private readonly AntdUI.Button _btnStart;
    private readonly AntdUI.Button _btnStop;
    private readonly AntdUI.Tag _tagStatus;
    private readonly AntdUI.Label _lblEndpoint;
    private readonly AntdUI.Label _lblClientCount;

    private readonly AntdUI.Select _cmbCategory;
    private readonly AntdUI.Input _txtTitle;
    private readonly AntdUI.Input _txtMessage;
    private readonly AntdUI.Button _btnBroadcast;

    private readonly ListBox _lstClients;
    private readonly TextBox _txtLogs;

    private bool _isShuttingDown;

    public ServerMainForm()
    {
        ClientSize = new Size(980, 680);
        MinimumSize = new Size(820, 580);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = CanvasColor;
        Text = "RAFIQ Notification Server (TCP)";

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = SurfaceColor,
            Padding = new Padding(24, 14, 24, 10)
        };
        var lblTitle = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 32,
            BackColor = SurfaceColor,
            Font = TitleFont,
            ForeColor = PrimaryBlue,
            Text = "RAFIQ Notification Server"
        };
        var lblSub = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = SurfaceColor,
            Font = BodyFont,
            ForeColor = TextSecondary,
            Text = "Multithreaded TCP server broadcasting real-time RAFIQ batch, course, and system notifications."
        };
        header.Controls.Add(lblSub);
        header.Controls.Add(lblTitle);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = CanvasColor,
            Padding = new Padding(20, 14, 20, 20)
        };

        // 1. Server Config & Status Row
        var configCard = CreateCard(120);
        configCard.Dock = DockStyle.Top;
        configCard.Padding = new Padding(16);

        configCard.Controls.Add(MakeLabel("IP Address", 16, 12, 150));
        _txtIp = new AntdUI.Input
        {
            Location = new Point(16, 34),
            Size = new Size(160, 34),
            Font = BodyFont,
            Radius = 6,
            Text = "127.0.0.1"
        };
        configCard.Controls.Add(_txtIp);

        configCard.Controls.Add(MakeLabel("Port", 188, 12, 90));
        _txtPort = new AntdUI.Input
        {
            Location = new Point(188, 34),
            Size = new Size(96, 34),
            Font = BodyFont,
            Radius = 6,
            Text = "9000"
        };
        configCard.Controls.Add(_txtPort);

        _btnStart = new AntdUI.Button
        {
            Location = new Point(300, 34),
            Size = new Size(124, 34),
            Font = BodyBoldFont,
            Radius = 6,
            Text = "Start Server",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Primary
        };
        _btnStart.Click += OnStartClicked;
        configCard.Controls.Add(_btnStart);

        _btnStop = new AntdUI.Button
        {
            Location = new Point(434, 34),
            Size = new Size(124, 34),
            Font = BodyBoldFont,
            Radius = 6,
            Text = "Stop Server",
            Cursor = Cursors.Hand,
            Enabled = false,
            Type = AntdUI.TTypeMini.Error
        };
        _btnStop.Click += OnStopClicked;
        configCard.Controls.Add(_btnStop);

        _tagStatus = new AntdUI.Tag
        {
            Location = new Point(580, 36),
            Size = new Size(96, 28),
            Font = BodyBoldFont,
            Radius = 6,
            Text = "Stopped",
            Type = AntdUI.TTypeMini.Default
        };
        configCard.Controls.Add(_tagStatus);

        _lblEndpoint = new AntdUI.Label
        {
            Location = new Point(688, 22),
            Size = new Size(240, 22),
            BackColor = SurfaceColor,
            Font = BodyBoldFont,
            ForeColor = TextPrimary,
            Text = "Endpoint: Not listening"
        };
        configCard.Controls.Add(_lblEndpoint);

        _lblClientCount = new AntdUI.Label
        {
            Location = new Point(688, 48),
            Size = new Size(240, 22),
            BackColor = SurfaceColor,
            Font = BodyFont,
            ForeColor = TextSecondary,
            Text = "Connected Clients: 0"
        };
        configCard.Controls.Add(_lblClientCount);

        // 2. Broadcast Card
        var broadcastCard = CreateCard(134);
        broadcastCard.Dock = DockStyle.Top;
        broadcastCard.Padding = new Padding(16);

        var lblBroadcastTitle = new AntdUI.Label
        {
            Location = new Point(16, 10),
            Size = new Size(300, 22),
            BackColor = SurfaceColor,
            Font = SectionFont,
            ForeColor = PrimaryBlue,
            Text = "Broadcast RAFIQ Notification"
        };
        broadcastCard.Controls.Add(lblBroadcastTitle);

        broadcastCard.Controls.Add(MakeLabel("Category", 16, 38, 180));
        _cmbCategory = new AntdUI.Select
        {
            Location = new Point(16, 60),
            Size = new Size(190, 34),
            Font = BodyFont,
            Radius = 6
        };
        _cmbCategory.Items.AddRange(["BatchAnnouncement", "CourseAnnouncement", "SystemNotification"]);
        _cmbCategory.SelectedIndex = 0;
        broadcastCard.Controls.Add(_cmbCategory);

        broadcastCard.Controls.Add(MakeLabel("Title", 218, 38, 200));
        _txtTitle = new AntdUI.Input
        {
            Location = new Point(218, 60),
            Size = new Size(220, 34),
            Font = BodyFont,
            Radius = 6,
            Text = "New Batch Available",
            PlaceholderText = "Notification title..."
        };
        broadcastCard.Controls.Add(_txtTitle);

        broadcastCard.Controls.Add(MakeLabel("Message", 450, 38, 260));
        _txtMessage = new AntdUI.Input
        {
            Location = new Point(450, 60),
            Size = new Size(320, 34),
            Font = BodyFont,
            Radius = 6,
            PlaceholderText = "Enter announcement message..."
        };
        broadcastCard.Controls.Add(_txtMessage);

        _btnBroadcast = new AntdUI.Button
        {
            Location = new Point(782, 60),
            Size = new Size(140, 34),
            Font = BodyBoldFont,
            Radius = 6,
            Text = "Broadcast",
            Cursor = Cursors.Hand,
            Enabled = false,
            Type = AntdUI.TTypeMini.Success
        };
        _btnBroadcast.Click += OnBroadcastClicked;
        broadcastCard.Controls.Add(_btnBroadcast);

        // 3. Split Connected Clients & Activity Logs
        var splitContainer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = CanvasColor,
            Margin = Padding.Empty
        };
        splitContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        splitContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        splitContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var clientsCard = CreateCard(0);
        clientsCard.Dock = DockStyle.Fill;
        clientsCard.Padding = new Padding(16);
        clientsCard.Margin = new Padding(0, 0, 12, 0);

        var lblClientsHeader = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 28,
            BackColor = SurfaceColor,
            Font = SectionFont,
            ForeColor = TextPrimary,
            Text = "Connected Clients"
        };
        _lstClients = new ListBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.FixedSingle,
            Font = BodyFont,
            BackColor = CanvasColor,
            ForeColor = TextPrimary
        };
        clientsCard.Controls.Add(_lstClients);
        clientsCard.Controls.Add(lblClientsHeader);

        var logsCard = CreateCard(0);
        logsCard.Dock = DockStyle.Fill;
        logsCard.Padding = new Padding(16);

        var lblLogsHeader = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 28,
            BackColor = SurfaceColor,
            Font = SectionFont,
            ForeColor = TextPrimary,
            Text = "Activity Logs"
        };
        _txtLogs = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 9.5F),
            BackColor = CanvasColor,
            ForeColor = TextPrimary
        };
        logsCard.Controls.Add(_txtLogs);
        logsCard.Controls.Add(lblLogsHeader);

        splitContainer.Controls.Add(clientsCard, 0, 0);
        splitContainer.Controls.Add(logsCard, 1, 0);

        body.Controls.Add(splitContainer);
        body.Controls.Add(CreateSpacer());
        body.Controls.Add(broadcastCard);
        body.Controls.Add(CreateSpacer());
        body.Controls.Add(configCard);

        Controls.Add(body);
        Controls.Add(header);

        _server.LogGenerated += (_, msg) => MarshalToUi(() => AppendLog(msg));
        _server.ClientsChanged += (_, clients) => MarshalToUi(() => UpdateClients(clients));
        _server.ServerStateChanged += (_, running) => MarshalToUi(() => UpdateServerState(running));

        FormClosing += OnFormClosing;
    }

    private void OnStartClicked(object? sender, EventArgs e)
    {
        if (!IPAddress.TryParse(_txtIp.Text.Trim(), out var ip))
        {
            MessageBox.Show(this, "Please enter a valid IPv4/IPv6 address (e.g. 127.0.0.1).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(_txtPort.Text.Trim(), out var port) || port < 1 || port > 65535)
        {
            MessageBox.Show(this, "Please enter a valid port number (1 - 65535).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _server.Start(ip, port);
        }
        catch (SocketException ex)
        {
            MessageBox.Show(this, $"Unable to start server: {ex.Message}", "Network Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Unable to start server: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void OnStopClicked(object? sender, EventArgs e)
    {
        _btnStop.Enabled = false;
        await _server.StopAsync();
    }

    private async void OnBroadcastClicked(object? sender, EventArgs e)
    {
        var title = _txtTitle.Text.Trim();
        var body = _txtMessage.Text.Trim();
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(body))
        {
            MessageBox.Show(this, "Please enter both a notification title and message.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var category = _cmbCategory.SelectedValue?.ToString()
            ?? (_cmbCategory.SelectedIndex >= 0 && _cmbCategory.SelectedIndex < _cmbCategory.Items.Count
                ? _cmbCategory.Items[_cmbCategory.SelectedIndex]?.ToString()
                : null)
            ?? "SystemNotification";

        _btnBroadcast.Enabled = false;
        try
        {
            var msg = new TcpNotificationMessage(category, title, body, "RAFIQ Server", DateTime.UtcNow);
            await _server.BroadcastAsync(msg);
            _txtMessage.Text = string.Empty;
        }
        finally
        {
            if (!IsDisposed && _server.IsRunning)
                _btnBroadcast.Enabled = true;
        }
    }

    private async void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_isShuttingDown && _server.IsRunning)
        {
            e.Cancel = true;
            _isShuttingDown = true;
            await _server.StopAsync();
            Close();
        }
    }

    private void UpdateServerState(bool running)
    {
        _btnStart.Enabled = !running;
        _txtIp.Enabled = !running;
        _txtPort.Enabled = !running;
        _btnStop.Enabled = running;
        _btnBroadcast.Enabled = running;
        _tagStatus.Text = running ? "Running" : "Stopped";
        _tagStatus.Type = running ? AntdUI.TTypeMini.Success : AntdUI.TTypeMini.Default;
        _lblEndpoint.Text = running ? $"Endpoint: {_server.ListeningEndpoint}" : "Endpoint: Not listening";
    }

    private void UpdateClients(IReadOnlyList<TcpClientSessionInfo> clients)
    {
        _lblClientCount.Text = $"Connected Clients: {clients.Count}";
        _lstClients.BeginUpdate();
        _lstClients.Items.Clear();
        foreach (var c in clients)
        {
            _lstClients.Items.Add($"{c.ClientId}  |  {c.RemoteEndPoint}  |  {c.ConnectedAtUtc.ToLocalTime():HH:mm:ss}");
        }
        _lstClients.EndUpdate();
    }

    private void AppendLog(string line)
    {
        _txtLogs.AppendText(line + Environment.NewLine);
    }

    private void MarshalToUi(Action action)
    {
        if (IsDisposed || Disposing || !IsHandleCreated)
            return;

        if (InvokeRequired)
            BeginInvoke(action);
        else
            action();
    }

    private static AntdUI.Panel CreateCard(int height) => new()
    {
        Height = height,
        Back = SurfaceColor,
        BorderColor = BorderColor,
        BorderWidth = 1F,
        Radius = 8
    };

    private static Panel CreateSpacer() => new()
    {
        Dock = DockStyle.Top,
        Height = 12,
        BackColor = CanvasColor
    };

    private static AntdUI.Label MakeLabel(string text, int x, int y, int width) => new()
    {
        Location = new Point(x, y),
        Size = new Size(width, 20),
        BackColor = SurfaceColor,
        Font = BodyBoldFont,
        ForeColor = TextPrimary,
        Text = text
    };
}
