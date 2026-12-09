using System.Globalization;
using System.Net.Http.Headers;
using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;

namespace RAFIQ.Services.Api;

public class BatchService : IBatchService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public BatchService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
    }

    public async Task<IReadOnlyList<BatchResponse>> GetBatchesAsync(CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.GetAsync("api/Batch/batches", cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<List<BatchResponse>>(response, cancellationToken);
    }

    public async Task<BatchResponse> GetBatchByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.GetAsync($"api/Batch/batch/{id}", cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<BatchResponse>(response, cancellationToken);
    }

    public async Task<BatchResponse> CreateBatchAsync(
        CreateBatchRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var queryParts = new[]
        {
            $"CourseTitle={Uri.EscapeDataString(request.CourseTitle)}",
            $"Description={Uri.EscapeDataString(request.Description)}",
            $"Round={request.Round.ToString(CultureInfo.InvariantCulture)}",
            $"StartDate={Uri.EscapeDataString(request.StartDate.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture))}",
            $"EndDate={Uri.EscapeDataString(request.EndDate.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture))}",
            $"LocationSnapShot.LocationName={Uri.EscapeDataString(request.LocationName)}",
            $"LocationSnapShot.GoogleMapsURL={Uri.EscapeDataString(request.GoogleMapsURL)}",
            $"Price={request.Price.ToString(CultureInfo.InvariantCulture)}",
            $"BatchStatus={Uri.EscapeDataString(request.BatchStatus.ToString())}",
            $"MaxCapacity={request.MaxCapacity.ToString(CultureInfo.InvariantCulture)}",
            $"CourseCategoryId={request.CourseCategoryId.ToString(CultureInfo.InvariantCulture)}",
            $"InstructorId={Uri.EscapeDataString(request.InstructorId)}"
        };

        var url = $"api/Batch/batch?{string.Join("&", queryParts)}";

        using var form = new MultipartFormDataContent();
        FileStream? fileStream = null;

        try
        {
            if (!string.IsNullOrWhiteSpace(request.ThumbnailSnapshotFilePath) &&
                File.Exists(request.ThumbnailSnapshotFilePath))
            {
                fileStream = File.OpenRead(request.ThumbnailSnapshotFilePath);
                var fileContent = new StreamContent(fileStream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(
                    GetImageMimeType(request.ThumbnailSnapshotFilePath));
                form.Add(fileContent, "ThumbnailSnapshot", Path.GetFileName(request.ThumbnailSnapshotFilePath));
            }

            var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
            using var response = await client.PostAsync(url, form, cancellationToken);

            return await ApiResponseHelper.EnsureSuccessAndReadAsync<BatchResponse>(response, cancellationToken);
        }
        finally
        {
            if (fileStream is not null)
                await fileStream.DisposeAsync();
        }
    }

    public async Task<BatchScheduleResponse> CreateBatchScheduleAsync(
        CreateBatchScheduleRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(request.Day.ToString()), "Day");
        form.Add(new StringContent(request.StartTime.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture)), "StartTime");
        form.Add(new StringContent(request.EndTime.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture)), "EndTime");
        form.Add(new StringContent(request.BatchId.ToString(CultureInfo.InvariantCulture)), "BatchId");

        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.PostAsync("api/Batch/batch-schedule", form, cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<BatchScheduleResponse>(response, cancellationToken);
    }

    public async Task<BatchEnrollmentResponse> EnrollInBatchAsync(int batchId, CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.PostAsync($"api/Batch/batch-enrollment?batchId={batchId}", null, cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<BatchEnrollmentResponse>(response, cancellationToken);
    }

    private static string GetImageMimeType(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        return ext switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };
    }
}
