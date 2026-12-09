using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;

namespace RAFIQ.Services.Api;

public class DashboardService : IDashboardService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DashboardService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
    }

    public async Task<AdminDashboardResponse> GetAdminDashboardAsync(CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.GetAsync("api/Dashboard/admin", cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<AdminDashboardResponse>(response, cancellationToken);
    }
}
