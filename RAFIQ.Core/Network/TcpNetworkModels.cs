namespace RAFIQ.Core.Network;

public sealed record TcpNotificationMessage(
    string Category,
    string Title,
    string Body,
    string Sender,
    DateTime TimestampUtc);

public sealed record TcpClientSessionInfo(
    string ClientId,
    string RemoteEndPoint,
    DateTime ConnectedAtUtc);
