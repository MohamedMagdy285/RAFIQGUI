using System.Net;
using System.Net.Http.Headers;
using RAFIQ.Core.Interfaces;
using RAFIQ.Services.Exceptions;

namespace RAFIQ.Services.Authentication;

public class AuthDelegatingHandler : DelegatingHandler
{
    private readonly IAuthManager _authManager;
    private readonly Uri _apiBaseUri;

    public AuthDelegatingHandler(IAuthManager authManager, Uri apiBaseUri)
    {
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));
        _apiBaseUri = apiBaseUri ?? throw new ArgumentNullException(nameof(apiBaseUri));
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var isTargetApi = IsTargetApiRequest(request.RequestUri);

        if (isTargetApi && _authManager.IsAuthenticated)
        {
            if (_authManager.IsTokenExpired)
            {
                _authManager.ClearSession();
                throw new ApiException(
                    HttpStatusCode.Unauthorized,
                    "Your session has expired. Please log in again.");
            }

            var token = _authManager.Token;
            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (isTargetApi && response.StatusCode == HttpStatusCode.Unauthorized && _authManager.IsAuthenticated)
        {
            _authManager.ClearSession();
        }

        return response;
    }

    private bool IsTargetApiRequest(Uri? requestUri)
    {
        if (requestUri is null)
            return false;

        if (!requestUri.IsAbsoluteUri)
            return true;

        return Uri.Compare(
                   _apiBaseUri,
                   requestUri,
                   UriComponents.SchemeAndServer,
                   UriFormat.SafeUnescaped,
                   StringComparison.OrdinalIgnoreCase) == 0
               && _apiBaseUri.IsBaseOf(requestUri);
    }
}

