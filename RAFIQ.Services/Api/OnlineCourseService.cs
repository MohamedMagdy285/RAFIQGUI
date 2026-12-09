using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;

namespace RAFIQ.Services.Api;

public class OnlineCourseService : IOnlineCourseService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public OnlineCourseService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
    }

    public async Task<IReadOnlyList<OnlineCourseResponse>> GetCoursesAsync(CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.GetAsync("api/OnlineCourse/courses", cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<List<OnlineCourseResponse>>(response, cancellationToken);
    }

    public async Task<OnlineCourseResponse> GetCourseByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.GetAsync($"api/OnlineCourse/course/{id}", cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<OnlineCourseResponse>(response, cancellationToken);
    }

    public async Task<OnlineCourseResponse> CreateCourseAsync(
        CreateOnlineCourseRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(request.Title), "Title");
        form.Add(new StringContent(request.Description), "Description");
        form.Add(new StringContent(request.OnlineCoursePrice.ToString(CultureInfo.InvariantCulture)), "OnlineCoursePrice");
        form.Add(new StringContent(request.CourseCategoryId.ToString(CultureInfo.InvariantCulture)), "CourseCategoryId");

        FileStream? fileStream = null;
        try
        {
            if (!string.IsNullOrWhiteSpace(request.ThumbnailFilePath) && File.Exists(request.ThumbnailFilePath))
            {
                fileStream = File.OpenRead(request.ThumbnailFilePath);
                var fileContent = new StreamContent(fileStream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(GetMimeType(request.ThumbnailFilePath));
                form.Add(fileContent, "Thumbnail", Path.GetFileName(request.ThumbnailFilePath));
            }

            var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
            using var response = await client.PostAsync("api/OnlineCourse/course", form, cancellationToken);

            return await ApiResponseHelper.EnsureSuccessAndReadAsync<OnlineCourseResponse>(response, cancellationToken);
        }
        finally
        {
            if (fileStream is not null)
                await fileStream.DisposeAsync();
        }
    }

    public async Task<SectionResponse> CreateSectionAsync(
        SectionDTO request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.PostAsJsonAsync(
            "api/OnlineCourse/section",
            request,
            ApiResponseHelper.JsonOptions,
            cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<SectionResponse>(response, cancellationToken);
    }

    public async Task<LessonResponse> CreateLessonAsync(
        CreateLessonRequest request,
        IProgress<UploadProgressInfo>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(request.Title), "Title");
        form.Add(new StringContent(request.Description), "Description");
        form.Add(new StringContent(request.SectionId.ToString(CultureInfo.InvariantCulture)), "SectionId");

        FileStream? videoStream = null;
        try
        {
            if (!string.IsNullOrWhiteSpace(request.VideoFilePath) && File.Exists(request.VideoFilePath))
            {
                videoStream = File.OpenRead(request.VideoFilePath);
                var videoContent = new ProgressStreamContent(videoStream, videoStream.Length, progress, cancellationToken);
                videoContent.Headers.ContentType = new MediaTypeHeaderValue(GetMimeType(request.VideoFilePath));
                form.Add(videoContent, "Video", Path.GetFileName(request.VideoFilePath));
            }

            var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
            using var response = await client.PostAsync("api/OnlineCourse/lesson", form, cancellationToken);

            return await ApiResponseHelper.EnsureSuccessAndReadAsync<LessonResponse>(response, cancellationToken);
        }
        finally
        {
            if (videoStream is not null)
                await videoStream.DisposeAsync();
        }
    }

    public async Task<string> GetLessonVideoAsync(int lessonId, CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.GetAsync($"api/OnlineCourse/lessons/{lessonId}/video", cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw await ApiResponseHelper.BuildApiExceptionAsync(response, cancellationToken);
        }

        var raw = (await response.Content.ReadAsStringAsync(cancellationToken)).Trim();
        if (raw.StartsWith('"') && raw.EndsWith('"'))
        {
            try
            {
                var unquoted = JsonSerializer.Deserialize<string>(raw, ApiResponseHelper.JsonOptions);
                if (unquoted is not null)
                    return unquoted;
            }
            catch (JsonException)
            {
                // Fall back to raw string if not valid JSON string literal.
            }
        }

        return raw;
    }

    public async Task<OnlineEnrollmentResponse> EnrollInCourseAsync(int courseId, CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient(ApiResponseHelper.HttpClientName);
        using var response = await client.PostAsync($"api/OnlineCourse/online-enrollment?courseId={courseId}", null, cancellationToken);

        return await ApiResponseHelper.EnsureSuccessAndReadAsync<OnlineEnrollmentResponse>(response, cancellationToken);
    }

    private static string GetMimeType(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        return ext switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            ".mp4" => "video/mp4",
            ".mov" => "video/quicktime",
            ".avi" => "video/x-msvideo",
            ".mkv" => "video/x-matroska",
            _ => "application/octet-stream"
        };
    }
}
