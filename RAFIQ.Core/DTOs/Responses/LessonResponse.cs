namespace RAFIQ.Core.DTOs.Responses;

public class LessonResponse
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int DurationInSeconds { get; set; }
    public int SectionId { get; set; }
}

