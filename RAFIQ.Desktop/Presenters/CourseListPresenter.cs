using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class CourseListPresenter : PresenterBase
{
    private readonly ICourseListView _view;
    private readonly IOnlineCourseService _courseService;
    private bool _isLoading;

    public CourseListPresenter(ICourseListView view, IOnlineCourseService courseService)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));

        _view.LoadRequested += OnLoadRequested;
    }

    private async void OnLoadRequested(object? sender, EventArgs e)
    {
        if (_isLoading)
            return;

        _isLoading = true;
        _view.ErrorMessage = string.Empty;
        _view.EmptyMessage = string.Empty;
        _view.IsLoading = true;

        try
        {
            IReadOnlyList<OnlineCourseResponse> courses = Array.Empty<OnlineCourseResponse>();
            var success = await ExecuteApiAsync(
                apiCall: async () => { courses = await _courseService.GetCoursesAsync(); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success)
            {
                _view.SetCourses(courses);
                if (courses.Count == 0)
                    _view.EmptyMessage = "No online courses are currently available.";
            }
        }
        finally
        {
            _isLoading = false;
            _view.IsLoading = false;
        }
    }
}

