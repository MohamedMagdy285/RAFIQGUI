using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;

namespace RAFIQ.Services.Api;

public class InstructorApplicationService : IInstructorApplicationService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public InstructorApplicationService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
    }

    public async Task ApplyAsync(
        CreateInstructorApplicationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(request.WorkPreference.ToString()), "WorkPreference");
        form.Add(new StringContent(request.JobRoleId.ToString(CultureInfo.InvariantCulture)), "JobRoleId");

        FileStream? resumeStream = null;
        try
        {
            if (!string.IsNullOrWhiteSpace(request.ResumeFilePath) && File.Exists(request.ResumeFilePath))
            {
                resumeStream = File.OpenRead(request.ResumeFilePath);
                var fileContent = new StreamContent(resumeStream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(GetDocumentMimeType(request.ResumeFilePath));
                form.Add(fileContent, "Resume", Path.GetFileName(request.ResumeFilePath));
            }

            var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
            using var response = await client.PostAsync("api/InstructorApplication/apply", form, cancellationToken);

            // Backend returns 201 Created() with empty body.
            if (!response.IsSuccessStatusCode)
            {
                throw await ApiResponseHelper.BuildApiExceptionAsync(response, cancellationToken);
            }
        }
        finally
        {
            if (resumeStream is not null)
                await resumeStream.DisposeAsync();
        }
    }

    public async Task<IReadOnlyList<ApplicationResponse>> GetApplicationsAsync(CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.GetAsync("api/InstructorApplication/applications", cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var ex = await ApiResponseHelper.BuildApiExceptionAsync(response, cancellationToken);
            if (ex.StatusCode == HttpStatusCode.BadRequest &&
                ex.Message.Contains("Applications is not found!", StringComparison.OrdinalIgnoreCase))
            {
                return Array.Empty<ApplicationResponse>();
            }

            throw ex;
        }

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<List<ApplicationResponse>>(response, cancellationToken);
    }

    public async Task<ApplicationResponse> GetApplicationByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.GetAsync($"api/InstructorApplication/application?id={id}", cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<ApplicationResponse>(response, cancellationToken);
    }

    public async Task AcceptOrRejectAsync(
        int id,
        ApplicationStauts status,
        CancellationToken cancellationToken = default)
    {
        if (status != ApplicationStauts.Approved && status != ApplicationStauts.Rejected)
            throw new ArgumentException("Only Approved or Rejected status values are valid.", nameof(status));

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(id.ToString(CultureInfo.InvariantCulture)), "Id");
        form.Add(new StringContent(status.ToString()), "ApplicationStauts");

        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.PostAsync("api/InstructorApplication/acceptance", form, cancellationToken);

        // Backend returns 200 OK() with empty body.
        if (!response.IsSuccessStatusCode)
        {
            throw await ApiResponseHelper.BuildApiExceptionAsync(response, cancellationToken);
        }
    }

    public async Task<ResumeFileResult> DownloadResumeAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.GetAsync($"api/InstructorApplication/{id}/resume", cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw await ApiResponseHelper.BuildApiExceptionAsync(response, cancellationToken);
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/pdf";
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
            ?? $"resume_{id}.pdf";

        return new ResumeFileResult(bytes, contentType, fileName);
    }

    private static string GetDocumentMimeType(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        return ext switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            _ => "application/octet-stream"
        };
    }
}
