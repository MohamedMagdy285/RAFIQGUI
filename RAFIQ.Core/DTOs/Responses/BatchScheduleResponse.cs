using RAFIQ.Core.Enums;

namespace RAFIQ.Core.DTOs.Responses;

public class BatchScheduleResponse
{
    public int Id { get; set; }
    public DaysOfWeek Day { get; set; }
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
    public int BatchId { get; set; }
}

