using RAFIQ.Core.Enums;

namespace RAFIQ.Core.DTOs.Responses;

public class OnlineEnrollmentResponse
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public EnrollmentStatus EnrollmentStatus { get; set; }
    public int CourseId { get; set; }
    public string? StudentId { get; set; }
}

