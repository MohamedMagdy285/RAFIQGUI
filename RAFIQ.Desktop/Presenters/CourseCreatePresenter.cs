using System.Globalization;
using RAFIQ.Core.Constants;
using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class CourseCreatePresenter : PresenterBase
{
    private readonly ICourseCreateView _view;
    private readonly IOnlineCourseService _courseService;
    private readonly IAuthManager _authManager;
    private bool _isSubmitting;

    public CourseCreatePresenter(
        ICourseCreateView view,
        IOnlineCourseService courseService,
        IAuthManager authManager)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));

        _view.SubmitRequested += OnSubmitRequested;
        _view.CancelRequested += (_, _) => _view.CloseForm();
    }

    private async void OnSubmitRequested(object? sender, EventArgs e)
    {
        if (_isSubmitting)
            return;

        _view.ErrorMessage = string.Empty;

        if (!_authManager.IsInRole(AppRoles.Instructor))
        {
            _view.ErrorMessage = "Only users with the Instructor role can create online courses.";
            return;
        }

        var title = _view.CourseTitle.Trim();
        var description = _view.Description.Trim();
        var thumbnailPath = _view.ThumbnailFilePath?.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            _view.ErrorMessage = "Course title is required.";
            return;
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            _view.ErrorMessage = "Description is required.";
            return;
        }

        if (!double.TryParse(_view.PriceText.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var price) || price < 0)
        {
            _view.ErrorMessage = "Please enter a valid non-negative price (e.g. 499.99).";
            return;
        }

        if (!int.TryParse(_view.CategoryIdText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var categoryId) || categoryId < 1)
        {
            _view.ErrorMessage = "Course Category ID must be a positive integer (>= 1).";
            return;
        }

        if (!string.IsNullOrWhiteSpace(thumbnailPath) && !File.Exists(thumbnailPath))
        {
            _view.ErrorMessage = "The selected thumbnail file does not exist.";
            return;
        }

        _isSubmitting = true;
        _view.IsLoading = true;

        try
        {
            OnlineCourseResponse? created = null;
            var request = new CreateOnlineCourseRequest
            {
                Title = title,
                Description = description,
                ThumbnailFilePath = string.IsNullOrWhiteSpace(thumbnailPath) ? null : thumbnailPath,
                OnlineCoursePrice = price,
                CourseCategoryId = categoryId
            };

            var success = await ExecuteApiAsync(
                apiCall: async () => { created = await _courseService.CreateCourseAsync(request); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success && created is not null)
            {
                _view.ShowSuccessAndClose(
                    $"Online course created successfully.\n\nCourse ID: {created.Id}\nTitle: {created.Title}");
            }
        }
        finally
        {
            _isSubmitting = false;
            _view.IsLoading = false;
        }
    }
}
