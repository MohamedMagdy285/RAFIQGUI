namespace RAFIQ.Core.DTOs.Requests;

public class CreateOnlineCourseRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ThumbnailFilePath { get; set; }
    public double OnlineCoursePrice { get; set; }
    public int CourseCategoryId { get; set; }
}

