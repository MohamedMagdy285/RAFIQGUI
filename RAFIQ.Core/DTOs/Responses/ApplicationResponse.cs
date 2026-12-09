using RAFIQ.Core.Enums;

namespace RAFIQ.Core.DTOs.Responses;

public class ApplicationResponse
{
    public int Id { get; set; }
    public string? InstructorId { get; set; }
    public string? ResumeURL { get; set; }
    public WorkPreference WorkPreference { get; set; }
    public ApplicationStauts ApplicationStauts { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? JobRole { get; set; }
}
