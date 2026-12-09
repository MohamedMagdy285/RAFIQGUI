using RAFIQ.Core.Enums;

namespace RAFIQ.Core.DTOs.Requests;

public class CreateBatchScheduleRequest
{
    public DaysOfWeek Day { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int BatchId { get; set; }
}
