using System.Net;
using RAFIQ.Services.Exceptions;

namespace RAFIQ.Desktop.Presenters;

public abstract class PresenterBase
{
    protected async Task<bool> ExecuteApiAsync(
        Func<Task> apiCall,
        Action<string> setGeneralError,
        Action<IReadOnlyDictionary<string, string[]>>? setFieldErrors = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await apiCall();
            return true;
        }
        catch (ApiException ex)
        {
            if (ex.StatusCode == HttpStatusCode.BadRequest &&
                ex.Errors is { Count: > 0 } &&
                setFieldErrors is not null)
            {
                setFieldErrors(ex.Errors);
                if (!string.IsNullOrWhiteSpace(ex.Message))
                    setGeneralError(ex.Message);
            }
            else if (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                setGeneralError(string.IsNullOrWhiteSpace(ex.Message)
                    ? "Invalid credentials or session expired. Please log in again."
                    : ex.Message);
            }
            else if (ex.StatusCode >= HttpStatusCode.InternalServerError)
            {
                setGeneralError("A server error occurred. Please try again later.");
            }
            else
            {
                setGeneralError(ex.Message);
            }

            return false;
        }
        catch (HttpRequestException)
        {
            setGeneralError("Cannot connect to the server. Please check your connection and API URL.");
            return false;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            setGeneralError("Operation was cancelled.");
            return false;
        }
        catch (TaskCanceledException)
        {
            setGeneralError("The request timed out. Please try again.");
            return false;
        }
    }
}

