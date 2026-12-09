using System.Net;
using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Services.Api;

internal sealed class ProgressStreamContent : HttpContent
{
    private const int BufferSize = 65536;

    private readonly Stream _source;
    private readonly long _totalBytes;
    private readonly IProgress<UploadProgressInfo>? _progress;
    private readonly CancellationToken _cancellationToken;

    public ProgressStreamContent(
        Stream source,
        long totalBytes,
        IProgress<UploadProgressInfo>? progress,
        CancellationToken cancellationToken)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
        _totalBytes = Math.Max(0, totalBytes);
        _progress = progress;
        _cancellationToken = cancellationToken;
    }

    protected override bool TryComputeLength(out long length)
    {
        length = _totalBytes;
        return true;
    }

    protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context)
    {
        var buffer = new byte[BufferSize];
        long totalSent = 0;
        int lastReportedPct = -1;

        if (_source.CanSeek)
            _source.Position = 0;

        _progress?.Report(new UploadProgressInfo(0, _totalBytes, 0, "Starting upload..."));

        int read;
        while ((read = await _source.ReadAsync(buffer.AsMemory(0, buffer.Length), _cancellationToken)) > 0)
        {
            await stream.WriteAsync(buffer.AsMemory(0, read), _cancellationToken);
            totalSent += read;

            var pct = _totalBytes > 0
                ? (int)Math.Min(100, (totalSent * 100L) / _totalBytes)
                : 100;

            if (pct != lastReportedPct || totalSent == _totalBytes)
            {
                lastReportedPct = pct;
                _progress?.Report(new UploadProgressInfo(
                    totalSent,
                    _totalBytes,
                    pct,
                    $"Uploading video: {pct}% ({totalSent / 1024.0:N0} KB / {_totalBytes / 1024.0:N0} KB)"));
            }
        }
    }
}
