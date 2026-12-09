using System.Globalization;
using RAFIQ.Core.Constants;
using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class SectionCreatePresenter : PresenterBase
{
    private readonly ISectionCreateView _view;
    private readonly IOnlineCourseService _courseService;
    private readonly IAuthManager _authManager;
    private bool _isSubmitting;

    public SectionCreatePresenter(
        ISectionCreateView view,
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
            _view.ErrorMessage = "Only users with the Instructor role can add course sections.";
            return;
        }

        var title = _view.SectionTitle.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            _view.ErrorMessage = "Section title is required.";
            return;
        }

        if (!int.TryParse(_view.CourseIdText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var courseId) || courseId < 1)
        {
            _view.ErrorMessage = "Course ID must be a positive integer (>= 1).";
            return;
        }

        _isSubmitting = true;
        _view.IsLoading = true;

        try
        {
            SectionResponse? created = null;
            var dto = new SectionDTO
            {
                Title = title,
                IsBonus = _view.IsBonus,
                CourseId = courseId
            };

            var success = await ExecuteApiAsync(
                apiCall: async () => { created = await _courseService.CreateSectionAsync(dto); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success && created is not null)
            {
                _view.ShowSuccessAndClose(
                    $"Section created successfully.\n\nSection ID: {created.Id}\nCourse ID: {created.CourseId}\nTitle: {created.Title}");
            }
        }
        finally
        {
            _isSubmitting = false;
            _view.IsLoading = false;
        }
    }
}
