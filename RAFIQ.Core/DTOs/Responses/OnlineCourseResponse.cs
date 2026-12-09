using RAFIQ.Core.Enums;

namespace RAFIQ.Core.DTOs.Responses;

public class OnlineCourseResponse
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Thumbnail { get; set; }
    public double OnlineCoursePrice { get; set; }
    public OnlineCourseStatus OnlineCourseStatus { get; set; }
    public int CourseCategoryId { get; set; }
    public string? InstructorId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

