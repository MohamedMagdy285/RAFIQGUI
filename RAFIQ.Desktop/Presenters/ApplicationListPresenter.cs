using RAFIQ.Core.Constants;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class ApplicationListPresenter : PresenterBase
{
    private readonly IApplicationListView _view;
    private readonly IInstructorApplicationService _applicationService;
    private readonly IAuthManager _authManager;
    private bool _isLoading;

    public ApplicationListPresenter(
        IApplicationListView view,
        IInstructorApplicationService applicationService,
        IAuthManager authManager)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _applicationService = applicationService ?? throw new ArgumentNullException(nameof(applicationService));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));

        _view.LoadRequested += OnLoadRequested;
    }

    private async void OnLoadRequested(object? sender, EventArgs e)
    {
        if (_isLoading)
            return;

        _view.ErrorMessage = string.Empty;
        _view.EmptyMessage = string.Empty;

        if (!_authManager.IsInRole(AppRoles.Admin))
        {
            _view.ErrorMessage = "Only users with the Admin role can view instructor applications.";
            return;
        }

        _isLoading = true;
        _view.IsLoading = true;

        try
        {
            IReadOnlyList<ApplicationResponse> applications = Array.Empty<ApplicationResponse>();
            var success = await ExecuteApiAsync(
                apiCall: async () => { applications = await _applicationService.GetApplicationsAsync(); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success)
            {
                _view.SetApplications(applications);
                if (applications.Count == 0)
                {
                    _view.EmptyMessage = "No instructor applications found.";
                }
            }
        }
        finally
        {
            _isLoading = false;
            _view.IsLoading = false;
        }
    }
}
