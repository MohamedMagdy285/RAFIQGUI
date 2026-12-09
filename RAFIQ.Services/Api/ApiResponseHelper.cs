using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using RAFIQ.Services.Exceptions;

namespace RAFIQ.Services.Api;

internal static class ApiResponseHelper
{
    public const string HttpClientName = "RafiqApi";

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task<T> EnsureSuccessAndReadAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            throw await BuildApiExceptionAsync(response, cancellationToken);
        }

        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
        if (result is null)
        {
            throw new ApiException(
                HttpStatusCode.InternalServerError,
                "The server returned an empty or invalid response.");
        }

        return result;
    }

    public static async Task<ApiException> BuildApiExceptionAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var rawContent = await response.Content.ReadAsStringAsync(cancellationToken);
        string? message = null;
        Dictionary<string, string[]>? fieldErrors = null;

        if (!string.IsNullOrWhiteSpace(rawContent))
        {
            try
            {
                using var doc = JsonDocument.Parse(rawContent);
                var root = doc.RootElement;

                if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty("errors", out var errorsElement) &&
                        errorsElement.ValueKind == JsonValueKind.Object)
                    {
                        fieldErrors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
                        foreach (var prop in errorsElement.EnumerateObject())
                        {
                            if (prop.Value.ValueKind == JsonValueKind.Array)
                            {
                                var msgs = prop.Value.EnumerateArray()
                                    .Where(e => e.ValueKind == JsonValueKind.String)
                                    .Select(e => e.GetString()!)
                                    .ToArray();

                                if (msgs.Length > 0)
                                    fieldErrors[prop.Name] = msgs;
                            }
                        }
                    }

                    if (root.TryGetProperty("detail", out var detailProp) && detailProp.ValueKind == JsonValueKind.String)
                        message = detailProp.GetString();
                    else if (root.TryGetProperty("message", out var msgProp) && msgProp.ValueKind == JsonValueKind.String)
                        message = msgProp.GetString();
                    else if (root.TryGetProperty("title", out var titleProp) && titleProp.ValueKind == JsonValueKind.String)
                        message = titleProp.GetString();
                }
                else if (root.ValueKind == JsonValueKind.String)
                {
                    message = root.GetString();
                }
            }
            catch (JsonException)
            {
                message = rawContent.Trim();
            }
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            message = response.StatusCode switch
            {
                HttpStatusCode.BadRequest => "The request was invalid. Please check your input.",
                HttpStatusCode.Unauthorized => "Invalid credentials or expired session.",
                HttpStatusCode.Forbidden => "You do not have permission to perform this action.",
                HttpStatusCode.NotFound => "The requested resource was not found.",
                HttpStatusCode.Conflict => "A conflict occurred with existing data.",
                _ => $"Request failed with status code {(int)response.StatusCode}."
            };
        }

        return new ApiException(response.StatusCode, message, fieldErrors);
    }
}

