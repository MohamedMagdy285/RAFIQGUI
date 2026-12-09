using System.Net.Http.Json;
using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;

namespace RAFIQ.Services.Api;

public class AccountService : IAccountService
{
    public const string HttpClientName = ApiResponseHelper.HttpClientName;

    private readonly IHttpClientFactory _httpClientFactory;

    public AccountService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
    }

    public async Task<UserResponse> LoginAsync(LoginDTO request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var client = _httpClientFactory.CreateClient(HttpClientName);
        using var response = await client.PostAsJsonAsync("api/Account/login", request, ApiResponseHelper.JsonOptions, cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<UserResponse>(response, cancellationToken);
    }

    public async Task<UserResponse> RegisterAsync(RegisterDTO request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var client = _httpClientFactory.CreateClient(HttpClientName);
        using var response = await client.PostAsJsonAsync("api/Account/register", request, ApiResponseHelper.JsonOptions, cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<UserResponse>(response, cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        var client = _httpClientFactory.CreateClient(HttpClientName);
        var url = $"api/Account/email-exists?email={Uri.EscapeDataString(email.Trim())}";
        using var response = await client.GetAsync(url, cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<bool>(response, cancellationToken);
    }

    public async Task<bool> PhoneNumberExistsAsync(string phoneNumber, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;

        var client = _httpClientFactory.CreateClient(HttpClientName);
        var url = $"api/Account/phoneNumber-exists?phoneNumber={Uri.EscapeDataString(phoneNumber.Trim())}";
        using var response = await client.GetAsync(url, cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<bool>(response, cancellationToken);
    }
}
