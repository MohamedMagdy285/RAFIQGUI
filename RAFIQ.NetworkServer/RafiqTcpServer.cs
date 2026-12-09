using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using RAFIQ.Core.Network;

namespace RAFIQ.NetworkServer;

public sealed class RafiqTcpServer : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private sealed class ClientSession : IDisposable
    {
        public string Id { get; }
        public TcpClient Client { get; }
        public NetworkStream Stream { get; }
        public string RemoteEndPoint { get; }
        public DateTime ConnectedAtUtc { get; }
        public SemaphoreSlim WriteLock { get; } = new(1, 1);
        public Task? LoopTask { get; set; }

        public ClientSession(string id, TcpClient client, NetworkStream stream, string remoteEndPoint)
        {
            Id = id;
            Client = client;
            Stream = stream;
            RemoteEndPoint = remoteEndPoint;
            ConnectedAtUtc = DateTime.UtcNow;
        }

        public void Dispose()
        {
            try { Stream.Dispose(); } catch { }
            try { Client.Dispose(); } catch { }
            WriteLock.Dispose();
        }
    }

    private readonly ConcurrentDictionary<string, ClientSession> _clients = new();
    private readonly object _lifecycleLock = new();

    private TcpListener? _listener;
    private CancellationTokenSource? _serverCts;
    private Task? _acceptTask;
    private int _clientCounter;
    private bool _disposed;

    public bool IsRunning
    {
        get
        {
            lock (_lifecycleLock)
            {
                return _listener is not null;
            }
        }
    }

    public string ListeningEndpoint { get; private set; } = string.Empty;

    public IReadOnlyList<TcpClientSessionInfo> GetConnectedClients()
        => _clients.Values
            .OrderBy(c => c.ConnectedAtUtc)
            .Select(c => new TcpClientSessionInfo(c.Id, c.RemoteEndPoint, c.ConnectedAtUtc))
            .ToList();

    public event EventHandler<IReadOnlyList<TcpClientSessionInfo>>? ClientsChanged;
    public event EventHandler<bool>? ServerStateChanged;
    public event EventHandler<string>? LogGenerated;

    public void Start(IPAddress ipAddress, int port)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(ipAddress);

        if (port is < 1 or > 65535)
            throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1 and 65535.");

        lock (_lifecycleLock)
        {
            if (_listener is not null)
                throw new InvalidOperationException("Server is already running.");

            var listener = new TcpListener(ipAddress, port);
            listener.Start();

            var cts = new CancellationTokenSource();
            _listener = listener;
            _serverCts = cts;
            ListeningEndpoint = $"{ipAddress}:{port}";
            _acceptTask = Task.Run(() => AcceptLoopAsync(listener, cts.Token), CancellationToken.None);
        }

        Log($"Server started on {ListeningEndpoint}.");
        ServerStateChanged?.Invoke(this, true);
    }

    public async Task StopAsync()
    {
        TcpListener? listener;
        CancellationTokenSource? cts;
        Task? acceptTask;

        lock (_lifecycleLock)
        {
            listener = _listener;
            cts = _serverCts;
            acceptTask = _acceptTask;

            _listener = null;
            _serverCts = null;
            _acceptTask = null;
            ListeningEndpoint = string.Empty;
        }

        if (listener is null && cts is null)
            return;

        Log("Stopping server...");

        try { cts?.Cancel(); } catch (ObjectDisposedException) { }
        try { listener?.Stop(); } catch (SocketException) { } catch (ObjectDisposedException) { }

        if (acceptTask is not null)
        {
            try { await acceptTask.ConfigureAwait(false); } catch { }
        }

        var sessions = _clients.Values.ToList();
        _clients.Clear();

        foreach (var session in sessions)
        {
            try { session.Stream.Close(); } catch { }
            try { session.Client.Close(); } catch { }
        }

        foreach (var session in sessions)
        {
            if (session.LoopTask is not null)
            {
                try { await session.LoopTask.ConfigureAwait(false); } catch { }
            }
            session.Dispose();
        }

        cts?.Dispose();

        ClientsChanged?.Invoke(this, Array.Empty<TcpClientSessionInfo>());
        ServerStateChanged?.Invoke(this, false);
        Log("Server stopped gracefully.");
    }

    public async Task<int> BroadcastAsync(TcpNotificationMessage notification, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(notification);

        var json = JsonSerializer.Serialize(notification, JsonOptions);
        var sessions = _clients.Values.ToList();
        var delivered = 0;

        foreach (var session in sessions)
        {
            if (await TrySendToSessionAsync(session, json, cancellationToken).ConfigureAwait(false))
                delivered++;
        }

        Log($"Broadcast [{notification.Category}] '{notification.Title}' -> {delivered}/{sessions.Count} client(s).");
        return delivered;
    }

    public Task<bool> SendToClientAsync(string clientId, TcpNotificationMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (!_clients.TryGetValue(clientId, out var session))
            return Task.FromResult(false);

        var json = JsonSerializer.Serialize(message, JsonOptions);
        return TrySendToSessionAsync(session, json, cancellationToken);
    }

    private async Task AcceptLoopAsync(TcpListener listener, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var tcpClient = await listener.AcceptTcpClientAsync(ct).ConfigureAwait(false);
                var id = $"Client-{Interlocked.Increment(ref _clientCounter)}";
                var endpoint = tcpClient.Client.RemoteEndPoint?.ToString() ?? "Unknown";
                var stream = tcpClient.GetStream();

                var session = new ClientSession(id, tcpClient, stream, endpoint);
                _clients[id] = session;

                Log($"Client connected: {id} ({endpoint}).");
                ClientsChanged?.Invoke(this, GetConnectedClients());

                session.LoopTask = Task.Run(() => HandleClientAsync(session, ct), CancellationToken.None);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (SocketException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (SocketException ex)
            {
                Log($"Accept socket error ({ex.SocketErrorCode}): {ex.Message}");
            }
        }
    }

    private async Task HandleClientAsync(ClientSession session, CancellationToken ct)
    {
        try
        {
            var welcome = new TcpNotificationMessage(
                "SystemNotification",
                "Connected to RAFIQ Server",
                $"Welcome {session.Id}! You will receive real-time RAFIQ announcements.",
                "RAFIQ Server",
                DateTime.UtcNow);
            await TrySendToSessionAsync(session, JsonSerializer.Serialize(welcome, JsonOptions), ct).ConfigureAwait(false);

            while (!ct.IsCancellationRequested)
            {
                var raw = await TcpFraming.ReadFrameAsync(session.Stream, ct).ConfigureAwait(false);
                if (raw is null)
                {
                    Log($"Client disconnected cleanly: {session.Id} ({session.RemoteEndPoint}).");
                    break;
                }

                var incoming = ParseMessage(raw, session.Id);
                Log($"Received from {session.Id} [{incoming.Category}]: {incoming.Body}");

                if (!string.Equals(incoming.Category, "ClientHello", StringComparison.OrdinalIgnoreCase))
                {
                    var ack = new TcpNotificationMessage(
                        "ServerReply",
                        "Message Acknowledged",
                        $"Server received your message: \"{incoming.Body}\"",
                        "RAFIQ Server",
                        DateTime.UtcNow);
                    if (await TrySendToSessionAsync(session, JsonSerializer.Serialize(ack, JsonOptions), ct).ConfigureAwait(false))
                    {
                        Log($"Sent acknowledgment to {session.Id}.");
                    }
                }
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Normal server shutdown
        }
        catch (ObjectDisposedException)
        {
            // Normal stream disposal on shutdown
        }
        catch (IOException) when (ct.IsCancellationRequested)
        {
            // Normal shutdown
        }
        catch (IOException ex)
        {
            Log($"Client {session.Id} connection lost: {ex.Message}");
        }
        catch (SocketException ex)
        {
            Log($"Client {session.Id} socket error ({ex.SocketErrorCode}): {ex.Message}");
        }
        catch (InvalidDataException ex)
        {
            Log($"Client {session.Id} framing error: {ex.Message}");
        }
        finally
        {
            if (_clients.TryRemove(session.Id, out var removed))
            {
                removed.Dispose();
                ClientsChanged?.Invoke(this, GetConnectedClients());
            }
        }
    }

    private async Task<bool> TrySendToSessionAsync(ClientSession session, string json, CancellationToken ct)
    {
        try
        {
            await session.WriteLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                await TcpFraming.WriteFrameAsync(session.Stream, json, ct).ConfigureAwait(false);
                return true;
            }
            finally
            {
                session.WriteLock.Release();
            }
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch (ObjectDisposedException)
        {
            return false;
        }
        catch (IOException ex)
        {
            Log($"Send failed to {session.Id}: {ex.Message}");
            return false;
        }
        catch (SocketException ex)
        {
            Log($"Send socket error to {session.Id}: {ex.Message}");
            return false;
        }
    }

    private static TcpNotificationMessage ParseMessage(string raw, string fallbackSender)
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

        return new TcpNotificationMessage("ClientMessage", "Client Message", raw, fallbackSender, DateTime.UtcNow);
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
            StopAsync().GetAwaiter().GetResult();
        }
        catch
        {
        }
    }
}
