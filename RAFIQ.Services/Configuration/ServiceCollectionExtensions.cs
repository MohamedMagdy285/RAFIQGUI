using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using RAFIQ.Core.Interfaces;
using RAFIQ.Services.Api;
using RAFIQ.Services.Authentication;

namespace RAFIQ.Services.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRafiqServices(this IServiceCollection services, string apiBaseUrl)
    {
        if (string.IsNullOrWhiteSpace(apiBaseUrl))
            throw new ArgumentException("API base URL must be configured.", nameof(apiBaseUrl));

        var normalizedBaseUrl = apiBaseUrl.EndsWith('/') ? apiBaseUrl : apiBaseUrl + "/";
        if (!Uri.TryCreate(normalizedBaseUrl, UriKind.Absolute, out var baseUri))
            throw new ArgumentException($"Invalid API base URL: '{apiBaseUrl}'.", nameof(apiBaseUrl));

        services.AddSingleton<IAuthManager, AuthManager>();

        services.AddTransient(sp => new AuthDelegatingHandler(
            sp.GetRequiredService<IAuthManager>(),
            baseUri));

        services.AddHttpClient(AccountService.HttpClientName, client =>
        {
            client.BaseAddress = baseUri;
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        })
        .AddHttpMessageHandler<AuthDelegatingHandler>();

        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IBatchService, BatchService>();
        services.AddScoped<IOnlineCourseService, OnlineCourseService>();
        services.AddScoped<IInstructorApplicationService, InstructorApplicationService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}

