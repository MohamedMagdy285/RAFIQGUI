using System.Buffers.Binary;
using System.Net.Sockets;
using System.Text;

namespace RAFIQ.Core.Network;

public static class TcpFraming
{
    private const int MaxFrameBytes = 1024 * 1024; // 1 MB safety guard

    public static async Task WriteFrameAsync(
        NetworkStream stream,
        string message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(message);

        var payload = Encoding.UTF8.GetBytes(message);
        if (payload.Length > MaxFrameBytes)
            throw new InvalidOperationException($"Message exceeds maximum frame size ({MaxFrameBytes} bytes).");

        var frame = new byte[4 + payload.Length];
        BinaryPrimitives.WriteInt32BigEndian(frame.AsSpan(0, 4), payload.Length);
        Buffer.BlockCopy(payload, 0, frame, 4, payload.Length);

        await stream.WriteAsync(frame, cancellationToken).ConfigureAwait(false);
        await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
    }

    public static async Task<string?> ReadFrameAsync(
        NetworkStream stream,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);

        var header = new byte[4];
        if (!await ReadExactAsync(stream, header, 4, cancellationToken).ConfigureAwait(false))
            return null;

        var length = BinaryPrimitives.ReadInt32BigEndian(header);
        if (length < 0 || length > MaxFrameBytes)
            throw new InvalidDataException($"Invalid TCP frame length: {length}.");

        if (length == 0)
            return string.Empty;

        var payload = new byte[length];
        if (!await ReadExactAsync(stream, payload, length, cancellationToken).ConfigureAwait(false))
            return null;

        return Encoding.UTF8.GetString(payload);
    }

    private static async Task<bool> ReadExactAsync(
        NetworkStream stream,
        byte[] buffer,
        int count,
        CancellationToken cancellationToken)
    {
        int offset = 0;
        while (offset < count)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(offset, count - offset), cancellationToken)
                .ConfigureAwait(false);
            if (read == 0)
                return false;

            offset += read;
        }
        return true;
    }
}
