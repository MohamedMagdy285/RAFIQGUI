using RAFIQ.Core.Constants;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class CourseDetailsPresenter : PresenterBase
{
    private readonly ICourseDetailsView _view;
    private readonly IOnlineCourseService _courseService;
    private readonly IAuthManager _authManager;
    private readonly int _courseId;
    private bool _isLoading;
    private bool _isEnrolling;

    public CourseDetailsPresenter(
        ICourseDetailsView view,
        IOnlineCourseService courseService,
        IAuthManager authManager,
        int courseId)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));
        _courseId = courseId;

        _view.IsEnrollVisible = _authManager.IsInRole(AppRoles.Student);
        _view.LoadRequested += OnLoadRequested;
        _view.EnrollClicked += OnEnrollClicked;
        _view.WatchLessonVideoRequested += (_, _) => _view.OpenLessonVideoForm();
        _view.BackRequested += (_, _) => _view.CloseDetails();
    }

    private async void OnLoadRequested(object? sender, EventArgs e)
    {
        if (_isLoading)
            return;

        _isLoading = true;
        _view.ErrorMessage = string.Empty;
        _view.IsLoading = true;

        try
        {
            OnlineCourseResponse? course = null;
            var success = await ExecuteApiAsync(
                apiCall: async () => { course = await _courseService.GetCourseByIdAsync(_courseId); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success && course is not null)
            {
                _view.DisplayCourse(course);
            }
        }
        finally
        {
            _isLoading = false;
            _view.IsLoading = false;
        }
    }

    private async void OnEnrollClicked(object? sender, EventArgs e)
    {
        if (_isLoading || _isEnrolling)
            return;

        if (!_authManager.IsInRole(AppRoles.Student))
        {
            _view.ErrorMessage = "Only users with the Student role can enroll in online courses.";
            return;
        }

        if (!_view.ConfirmEnrollment("Are you sure you want to enroll in this online course?"))
            return;

        _isEnrolling = true;
        _view.ErrorMessage = string.Empty;
        _view.IsLoading = true;

        try
        {
            OnlineEnrollmentResponse? enrollment = null;
            var success = await ExecuteApiAsync(
                apiCall: async () => { enrollment = await _courseService.EnrollInCourseAsync(_courseId); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success && enrollment is not null)
            {
                _view.ShowInfoMessage(
                    $"Enrolled in online course successfully.\n\n" +
                    $"Enrollment ID: {enrollment.Id}\n" +
                    $"Course ID: {enrollment.CourseId}\n" +
                    $"Status: {enrollment.EnrollmentStatus}\n" +
                    $"Created At: {enrollment.CreatedAt:yyyy-MM-dd HH:mm}");
            }
        }
        finally
        {
            _isEnrolling = false;
            _view.IsLoading = false;
        }
    }
}
