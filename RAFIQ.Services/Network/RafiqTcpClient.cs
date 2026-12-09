using System.Net.Sockets;
using System.Text.Json;
using RAFIQ.Core.Network;

namespace RAFIQ.Services.Network;

public sealed class RafiqTcpClient : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private readonly object _stateLock = new();

    private TcpClient? _client;
    private NetworkStream? _stream;
    private CancellationTokenSource? _receiveCts;
    private Task? _receiveTask;
    private string _endpoint = string.Empty;
    private bool _disposed;

    public bool IsConnected
    {
        get
        {
            lock (_stateLock)
            {
                return _client is { Connected: true } && _stream is not null;
            }
        }
    }

    public string CurrentEndpoint
    {
        get
        {
            lock (_stateLock)
            {
                return _endpoint;
            }
        }
    }

    public event EventHandler<TcpNotificationMessage>? MessageReceived;
    public event EventHandler<(bool IsConnected, string Endpoint)>? ConnectionStateChanged;
    public event EventHandler<string>? LogGenerated;

    public async Task ConnectAsync(string host, int port, string senderName, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (string.IsNullOrWhiteSpace(host))
            throw new ArgumentException("Server IP/host is required.", nameof(host));
        if (port is < 1 or > 65535)
            throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1 and 65535.");

        await DisconnectAsync().ConfigureAwait(false);

        var tcpClient = new TcpClient();
        var endpoint = $"{host.Trim()}:{port}";
        Log($"Connecting to {endpoint}...");

        try
        {
            await tcpClient.ConnectAsync(host.Trim(), port, cancellationToken).ConfigureAwait(false);
            var stream = tcpClient.GetStream();
            var cts = new CancellationTokenSource();

            lock (_stateLock)
            {
                _client = tcpClient;
                _stream = stream;
                _receiveCts = cts;
                _endpoint = endpoint;
            }

            Log($"Connected to {endpoint}.");
            ConnectionStateChanged?.Invoke(this, (true, endpoint));

            // Send initial registration/greeting frame to server
            var hello = new TcpNotificationMessage(
                "ClientHello",
                "Client Connected",
                $"{senderName} joined RAFIQ live notifications.",
                senderName,
                DateTime.UtcNow);
            await SendRawFrameAsync(JsonSerializer.Serialize(hello, JsonOptions), cancellationToken).ConfigureAwait(false);

            _receiveTask = Task.Run(() => ReceiveLoopAsync(stream, endpoint, cts.Token), CancellationToken.None);
        }
        catch (OperationCanceledException)
        {
            tcpClient.Dispose();
            Log("Connection attempt cancelled.");
            throw;
        }
        catch (SocketException ex)
        {
            tcpClient.Dispose();
            Log($"Connection failed ({ex.SocketErrorCode}): {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            tcpClient.Dispose();
            Log($"Connection failed: {ex.Message}");
            throw;
        }
    }

    public async Task SendMessageAsync(string senderName, string text, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (string.IsNullOrWhiteSpace(text))
            return;

        var msg = new TcpNotificationMessage(
            "ClientMessage",
            "Client Message",
            text.Trim(),
            string.IsNullOrWhiteSpace(senderName) ? "Desktop Client" : senderName,
            DateTime.UtcNow);

        var json = JsonSerializer.Serialize(msg, JsonOptions);
        await SendRawFrameAsync(json, cancellationToken).ConfigureAwait(false);
        Log($"Sent: {msg.Body}");
    }

    public async Task DisconnectAsync()
    {
        CancellationTokenSource? cts;
        Task? receiveTask;
        TcpClient? client;
        NetworkStream? stream;
        string endpoint;

        lock (_stateLock)
        {
            cts = _receiveCts;
            receiveTask = _receiveTask;
            client = _client;
            stream = _stream;
            endpoint = _endpoint;

            _receiveCts = null;
            _receiveTask = null;
            _client = null;
            _stream = null;
            _endpoint = string.Empty;
        }

        if (cts is null && client is null && stream is null)
            return;

        try
        {
            cts?.Cancel();
        }
        catch (ObjectDisposedException)
        {
        }

        try
        {
            stream?.Close();
            stream?.Dispose();
        }
        catch (ObjectDisposedException)
        {
        }

        try
        {
            client?.Close();
            client?.Dispose();
        }
        catch (ObjectDisposedException)
        {
        }

        if (receiveTask is not null)
        {
            try
            {
                await receiveTask.ConfigureAwait(false);
            }
            catch
            {
                // Receive loop handles expected disconnect/cancellation exceptions.
            }
        }

        cts?.Dispose();

        if (!string.IsNullOrEmpty(endpoint))
            Log($"Disconnected from {endpoint}.");

        ConnectionStateChanged?.Invoke(this, (false, string.Empty));
    }

    private async Task SendRawFrameAsync(string frameText, CancellationToken cancellationToken)
    {
        NetworkStream? stream;
        lock (_stateLock)
        {
            stream = _stream;
        }

        if (stream is null)
            throw new InvalidOperationException("Not connected to the TCP server.");

        await _writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await TcpFraming.WriteFrameAsync(stream, frameText, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    private async Task ReceiveLoopAsync(NetworkStream stream, string endpoint, CancellationToken ct)
    {
        var remoteClosed = false;
        try
        {
            while (!ct.IsCancellationRequested)
            {
                var raw = await TcpFraming.ReadFrameAsync(stream, ct).ConfigureAwait(false);
                if (raw is null)
                {
                    remoteClosed = true;
                    Log($"Server closed the connection ({endpoint}).");
                    break;
                }

                var msg = ParseNotification(raw);
                Log($"Received [{msg.Category}] {msg.Title}: {msg.Body}");
                MessageReceived?.Invoke(this, msg);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Normal disconnect/shutdown
        }
        catch (ObjectDisposedException)
        {
            // Normal stream disposal during disconnect
        }
        catch (IOException ex) when (ct.IsCancellationRequested)
        {
            _ = ex;
        }
        catch (IOException ex)
        {
            remoteClosed = true;
            Log($"Connection lost ({ex.Message}).");
        }
        catch (SocketException ex)
        {
            remoteClosed = true;
            Log($"Socket error ({ex.SocketErrorCode}): {ex.Message}");
        }
        catch (InvalidDataException ex)
        {
            remoteClosed = true;
            Log($"Framing error: {ex.Message}");
        }

        if (remoteClosed)
        {
            await CleanupRemoteDisconnectAsync().ConfigureAwait(false);
        }
    }

    private async Task CleanupRemoteDisconnectAsync()
    {
        bool hadActive;
        lock (_stateLock)
        {
            hadActive = _client is not null || _stream is not null;
        }

        if (hadActive)
        {
            // Avoid awaiting _receiveTask from inside itself.
            CancellationTokenSource? cts;
            TcpClient? client;
            NetworkStream? stream;
            lock (_stateLock)
            {
                cts = _receiveCts;
                client = _client;
                stream = _stream;
                _receiveCts = null;
                _receiveTask = null;
                _client = null;
                _stream = null;
                _endpoint = string.Empty;
            }

            try { stream?.Dispose(); } catch { }
            try { client?.Dispose(); } catch { }
            try { cts?.Dispose(); } catch { }

            ConnectionStateChanged?.Invoke(this, (false, string.Empty));
        }

        await Task.CompletedTask;
    }

    private static TcpNotificationMessage ParseNotification(string raw)
    {
        try
        {
            var parsed = JsonSerializer.Deserialize<TcpNotificationMessage>(raw, JsonOptions);
            if (parsed is not null)
                return parsed;
        }
        catch (JsonException)
        {
        }

        return new TcpNotificationMessage("SystemNotification", "Server Message", raw, "Server", DateTime.UtcNow);
    }

    private void Log(string entry)
        => LogGenerated?.Invoke(this, $"[{DateTime.Now:HH:mm:ss}] {entry}");

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;

        try
        {
            DisconnectAsync().GetAwaiter().GetResult();
        }
        catch
        {
        }
        _writeLock.Dispose();
    }
}
