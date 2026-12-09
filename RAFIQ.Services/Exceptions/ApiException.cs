using System.Net;

namespace RAFIQ.Services.Exceptions;

public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public IReadOnlyDictionary<string, string[]>? Errors { get; }

    public ApiException(
        HttpStatusCode statusCode,
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        Errors = errors;
    }
}

