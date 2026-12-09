namespace RAFIQ.Core.DTOs.Requests;

public class CreateLessonRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? VideoFilePath { get; set; }
    public int SectionId { get; set; }
}

