namespace RAFIQ.Desktop.Views;

public sealed record CategoryCountItem(int CategoryId, string Label, int Count, decimal AveragePrice);

public sealed record BatchStatusCountItem(string StatusName, int Count, int TotalCapacity, int TotalMaxCapacity);

public sealed record ReportsStatisticsData(
    int TotalCourses,
    int TotalBatches,
    int TotalCourseCategories,
    int TotalActiveBatches,
    IReadOnlyList<CategoryCountItem> CoursesByCategory,
    IReadOnlyList<BatchStatusCountItem> BatchesByStatus);

public interface IReportsStatisticsView
{
    event EventHandler? LoadRequested;

    bool IsLoading { set; }
    string ErrorMessage { set; }

    void RenderReport(ReportsStatisticsData data);
    void ShowEmptyState(string message);
}
