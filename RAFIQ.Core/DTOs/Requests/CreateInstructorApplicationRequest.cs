using RAFIQ.Core.Enums;

namespace RAFIQ.Core.DTOs.Requests;

public class CreateInstructorApplicationRequest
{
    public string ResumeFilePath { get; set; } = string.Empty;
    public WorkPreference WorkPreference { get; set; }
    public int JobRoleId { get; set; }
}
