namespace RAFIQ.Core.DTOs.Responses;

public class AdminDashboardResponse
{
    public string? Id { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public List<ApplicationResponse>? Applications { get; set; }
    public int TotalPendingApplication { get; set; }
    public int TotalUsers { get; set; }
    public int TotalOnlineEnrollment { get; set; }
    public int TotalBatchEnrollment { get; set; }
}
