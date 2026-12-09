using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Core.Interfaces;

public interface IBatchService
{
    Task<IReadOnlyList<BatchResponse>> GetBatchesAsync(CancellationToken cancellationToken = default);
    Task<BatchResponse> GetBatchByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<BatchResponse> CreateBatchAsync(CreateBatchRequest request, CancellationToken cancellationToken = default);
    Task<BatchScheduleResponse> CreateBatchScheduleAsync(CreateBatchScheduleRequest request, CancellationToken cancellationToken = default);
    Task<BatchEnrollmentResponse> EnrollInBatchAsync(int batchId, CancellationToken cancellationToken = default);
}

