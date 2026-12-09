using RAFIQ.Core.Enums;

namespace RAFIQ.Core.DTOs.Responses;

public class BatchEnrollmentResponse
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public EnrollmentStatus EnrollmentStatus { get; set; }
    public int BatchId { get; set; }
    public string? StudentId { get; set; }
}

