using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Core.Interfaces;

public interface IDashboardService
{
    Task<AdminDashboardResponse> GetAdminDashboardAsync(CancellationToken cancellationToken = default);
}
