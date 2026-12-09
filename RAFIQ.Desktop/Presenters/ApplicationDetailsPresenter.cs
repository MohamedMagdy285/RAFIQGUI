using RAFIQ.Core.Constants;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class ApplicationDetailsPresenter : PresenterBase
{
    private readonly IApplicationDetailsView _view;
    private readonly IInstructorApplicationService _applicationService;
    private readonly IAuthManager _authManager;
    private readonly int _applicationId;
    private bool _isBusy;

    public ApplicationDetailsPresenter(
        IApplicationDetailsView view,
        IInstructorApplicationService applicationService,
        IAuthManager authManager,
        int applicationId)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _applicationService = applicationService ?? throw new ArgumentNullException(nameof(applicationService));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));
        _applicationId = applicationId;

        _view.IsActionable = false;
        _view.LoadRequested += OnLoadRequested;
        _view.SaveResumeRequested += OnSaveResumeRequested;
        _view.OpenResumeRequested += OnOpenResumeRequested;
        _view.ApproveRequested += OnApproveRequested;
        _view.RejectRequested += OnRejectRequested;
        _view.CloseRequested += (_, _) => _view.CloseDetails();
    }

    private async void OnLoadRequested(object? sender, EventArgs e)
    {
        await LoadApplicationAsync();
    }

    private async Task LoadApplicationAsync()
    {
        if (_isBusy)
            return;

        _view.ErrorMessage = string.Empty;

        if (!_authManager.IsInRole(AppRoles.Admin))
        {
            _view.IsActionable = false;
            _view.ErrorMessage = "Only users with the Admin role can view application management details.";
            return;
        }

        _isBusy = true;
        _view.IsLoading = true;

        try
        {
            ApplicationResponse? app = null;
            var success = await ExecuteApiAsync(
                apiCall: async () => { app = await _applicationService.GetApplicationByIdAsync(_applicationId); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success && app is not null)
            {
                _view.DisplayApplication(app);
                _view.IsActionable = app.ApplicationStauts == ApplicationStauts.Pending;
            }
        }
        finally
        {
            _isBusy = false;
            _view.IsLoading = false;
        }
    }

    private async void OnSaveResumeRequested(object? sender, EventArgs e)
    {
        await DownloadResumeCoreAsync(openInViewer: false);
    }

    private async void OnOpenResumeRequested(object? sender, EventArgs e)
    {
        await DownloadResumeCoreAsync(openInViewer: true);
    }

    private async Task DownloadResumeCoreAsync(bool openInViewer)
    {
        if (_isBusy)
            return;

        _view.ErrorMessage = string.Empty;

        if (!_authManager.IsInRole(AppRoles.Admin))
        {
            _view.ErrorMessage = "Only users with the Admin role can download applicant resumes.";
            return;
        }

        _isBusy = true;
        _view.IsLoading = true;

        try
        {
            ResumeFileResult? resume = null;
            var success = await ExecuteApiAsync(
                apiCall: async () => { resume = await _applicationService.DownloadResumeAsync(_applicationId); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success && resume is not null)
            {
                if (openInViewer)
                    _view.OpenResumeInDefaultViewer(resume);
                else
                    _view.SaveResumeFile(resume);
            }
        }
        finally
        {
            _isBusy = false;
            _view.IsLoading = false;
        }
    }

    private async void OnApproveRequested(object? sender, EventArgs e)
    {
        await ProcessAcceptanceAsync(ApplicationStauts.Approved);
    }

    private async void OnRejectRequested(object? sender, EventArgs e)
    {
        await ProcessAcceptanceAsync(ApplicationStauts.Rejected);
    }

    private async Task ProcessAcceptanceAsync(ApplicationStauts targetStatus)
    {
        if (_isBusy)
            return;

        _view.ErrorMessage = string.Empty;

        if (!_authManager.IsInRole(AppRoles.Admin))
        {
            _view.IsActionable = false;
            _view.ErrorMessage = "Only users with the Admin role can approve or reject applications.";
            return;
        }

        if (targetStatus != ApplicationStauts.Approved && targetStatus != ApplicationStauts.Rejected)
        {
            _view.ErrorMessage = "Invalid acceptance status.";
            return;
        }

        var actionVerb = targetStatus == ApplicationStauts.Approved ? "approve" : "reject";
        if (!_view.ConfirmAction($"Are you sure you want to {actionVerb} application #{_applicationId}?"))
            return;

        _isBusy = true;
        _view.IsLoading = true;

        var succeeded = false;
        try
        {
            succeeded = await ExecuteApiAsync(
                apiCall: () => _applicationService.AcceptOrRejectAsync(_applicationId, targetStatus),
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (succeeded)
            {
                _view.MarkChanged();
                _view.ShowInfoMessage($"Application #{_applicationId} has been {targetStatus}.");
            }
        }
        finally
        {
            _isBusy = false;
            _view.IsLoading = false;
        }

        if (succeeded)
        {
            await LoadApplicationAsync();
        }
    }
}
