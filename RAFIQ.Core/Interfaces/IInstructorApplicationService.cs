using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Enums;

namespace RAFIQ.Core.Interfaces;

public interface IInstructorApplicationService
{
    Task ApplyAsync(CreateInstructorApplicationRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApplicationResponse>> GetApplicationsAsync(CancellationToken cancellationToken = default);
    Task<ApplicationResponse> GetApplicationByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AcceptOrRejectAsync(int id, ApplicationStauts status, CancellationToken cancellationToken = default);
    Task<ResumeFileResult> DownloadResumeAsync(int id, CancellationToken cancellationToken = default);
}
