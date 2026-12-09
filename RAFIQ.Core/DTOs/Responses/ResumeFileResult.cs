namespace RAFIQ.Core.DTOs.Responses;

public sealed record ResumeFileResult(
    byte[] Content,
    string ContentType,
    string FileName);
