using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class ReportsStatisticsPresenter : PresenterBase
{
    private readonly IReportsStatisticsView _view;
    private readonly IOnlineCourseService _courseService;
    private readonly IBatchService _batchService;
    private bool _isLoading;

    public ReportsStatisticsPresenter(
        IReportsStatisticsView view,
        IOnlineCourseService courseService,
        IBatchService batchService)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
        _batchService = batchService ?? throw new ArgumentNullException(nameof(batchService));

        _view.LoadRequested += OnLoadRequested;
    }

    private async void OnLoadRequested(object? sender, EventArgs e)
    {
        if (_isLoading)
            return;

        _isLoading = true;
        _view.IsLoading = true;
        _view.ErrorMessage = string.Empty;

        try
        {
            IReadOnlyList<OnlineCourseResponse> courses = Array.Empty<OnlineCourseResponse>();
            IReadOnlyList<BatchResponse> batches = Array.Empty<BatchResponse>();

            var ok = await ExecuteApiAsync(
                async () =>
                {
                    var coursesTask = _courseService.GetCoursesAsync();
                    var batchesTask = _batchService.GetBatchesAsync();
                    await Task.WhenAll(coursesTask, batchesTask);

                    courses = await coursesTask;
                    batches = await batchesTask;
                },
                msg => _view.ErrorMessage = msg);

            if (!ok)
                return;

            if (courses.Count == 0 && batches.Count == 0)
            {
                _view.ShowEmptyState("No courses or batches were returned by the API yet.");
                return;
            }

            var coursesByCategory = courses
                .GroupBy(c => c.CourseCategoryId)
                .OrderBy(g => g.Key)
                .Select(g => new CategoryCountItem(
                    g.Key,
                    $"Category #{g.Key}",
                    g.Count(),
                    Math.Round((decimal)g.Average(c => c.OnlineCoursePrice), 2)))
                .ToList();

            var batchesByStatus = batches
                .GroupBy(b => b.BatchStatus)
                .OrderBy(g => (int)g.Key)
                .Select(g => new BatchStatusCountItem(
                    g.Key.ToString(),
                    g.Count(),
                    g.Sum(b => b.Capacity),
                    g.Sum(b => b.MaxCapacity)))
                .ToList();

            var activeBatches = batches.Count(b =>
                b.BatchStatus == BatchStatus.Available ||
                b.BatchStatus == BatchStatus.OnGoing);

            var data = new ReportsStatisticsData(
                TotalCourses: courses.Count,
                TotalBatches: batches.Count,
                TotalCourseCategories: coursesByCategory.Count,
                TotalActiveBatches: activeBatches,
                CoursesByCategory: coursesByCategory,
                BatchesByStatus: batchesByStatus);

            _view.RenderReport(data);
        }
        finally
        {
            _isLoading = false;
            _view.IsLoading = false;
        }
    }
}
