using System.Globalization;
using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class InstructorApplicationPresenter : PresenterBase
{
    private readonly IInstructorApplicationView _view;
    private readonly IInstructorApplicationService _applicationService;
    private readonly IAuthManager _authManager;
    private bool _isSubmitting;

    public InstructorApplicationPresenter(
        IInstructorApplicationView view,
        IInstructorApplicationService applicationService,
        IAuthManager authManager)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _applicationService = applicationService ?? throw new ArgumentNullException(nameof(applicationService));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));

        _view.SubmitRequested += OnSubmitRequested;
        _view.CancelRequested += (_, _) => _view.CloseForm();
    }

    private async void OnSubmitRequested(object? sender, EventArgs e)
    {
        if (_isSubmitting)
            return;

        _view.ErrorMessage = string.Empty;

        if (!_authManager.IsAuthenticated)
        {
            _view.ErrorMessage = "You must be logged in to submit an instructor application.";
            return;
        }

        var resumePath = _view.ResumeFilePath?.Trim();
        if (string.IsNullOrWhiteSpace(resumePath) || !File.Exists(resumePath))
        {
            _view.ErrorMessage = "Please select a valid resume file.";
            return;
        }

        if (!int.TryParse(_view.JobRoleIdText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var jobRoleId) || jobRoleId < 1)
        {
            _view.ErrorMessage = "Job Role ID must be a positive integer (>= 1).";
            return;
        }

        _isSubmitting = true;
        _view.IsLoading = true;

        try
        {
            var request = new CreateInstructorApplicationRequest
            {
                ResumeFilePath = resumePath,
                WorkPreference = _view.SelectedWorkPreference,
                JobRoleId = jobRoleId
            };

            var success = await ExecuteApiAsync(
                apiCall: () => _applicationService.ApplyAsync(request),
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success)
            {
                _view.ShowSuccessAndClose(
                    $"Instructor application submitted successfully.\n\nWork Preference: {request.WorkPreference}\nJob Role ID: {request.JobRoleId}");
            }
        }
        finally
        {
            _isSubmitting = false;
            _view.IsLoading = false;
        }
    }
}
