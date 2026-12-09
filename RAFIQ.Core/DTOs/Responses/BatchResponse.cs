using RAFIQ.Core.Enums;

namespace RAFIQ.Core.DTOs.Responses;

public class BatchResponse
{
    public int Id { get; set; }
    public string? CourseTitle { get; set; }
    public string? Description { get; set; }
    public string? Thumbnail { get; set; }
    public int Round { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? LocationName { get; set; }
    public string? GoogleMapsURL { get; set; }
    public double Price { get; set; }
    public BatchStatus BatchStatus { get; set; }
    public int Capacity { get; set; }
    public int MaxCapacity { get; set; }
    public int CourseCategoryId { get; set; }
    public string? InstructorId { get; set; }
    public List<BatchScheduleResponse>? BatchSchedules { get; set; }
}

