using RAFIQ.Core.Enums;

namespace RAFIQ.Core.DTOs.Requests;

public class CreateBatchRequest
{
    public string CourseTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Round { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string GoogleMapsURL { get; set; } = string.Empty;
    public double Price { get; set; }
    public BatchStatus BatchStatus { get; set; }
    public int MaxCapacity { get; set; }
    public int CourseCategoryId { get; set; }
    public string InstructorId { get; set; } = string.Empty;
    public string? ThumbnailSnapshotFilePath { get; set; }
}
