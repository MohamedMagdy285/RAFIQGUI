namespace RAFIQ.Core.DTOs.Responses;

public sealed record UploadProgressInfo(
    long BytesSent,
    long TotalBytes,
    int Percentage,
    string StatusMessage);
