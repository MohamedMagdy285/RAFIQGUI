using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Core.Interfaces;

public interface IOnlineCourseService
{
    Task<IReadOnlyList<OnlineCourseResponse>> GetCoursesAsync(CancellationToken cancellationToken = default);
    Task<OnlineCourseResponse> GetCourseByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<OnlineCourseResponse> CreateCourseAsync(CreateOnlineCourseRequest request, CancellationToken cancellationToken = default);
    Task<SectionResponse> CreateSectionAsync(SectionDTO request, CancellationToken cancellationToken = default);
    Task<LessonResponse> CreateLessonAsync(
        CreateLessonRequest request,
        IProgress<UploadProgressInfo>? progress = null,
        CancellationToken cancellationToken = default);
    Task<string> GetLessonVideoAsync(int lessonId, CancellationToken cancellationToken = default);
    Task<OnlineEnrollmentResponse> EnrollInCourseAsync(int courseId, CancellationToken cancellationToken = default);
}

