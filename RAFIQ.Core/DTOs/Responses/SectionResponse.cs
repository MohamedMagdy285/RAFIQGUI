namespace RAFIQ.Core.DTOs.Responses;

public class SectionResponse
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public bool IsBonus { get; set; }
    public int CourseId { get; set; }
    public List<LessonResponse>? Lessons { get; set; }
}

