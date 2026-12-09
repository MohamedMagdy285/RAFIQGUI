using RAFIQ.Core.Constants;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class AdminDashboardPresenter : PresenterBase
{
    private readonly IAdminDashboardView _view;
    private readonly IDashboardService _dashboardService;
    private readonly IAuthManager _authManager;
    private bool _isLoading;

    public AdminDashboardPresenter(
        IAdminDashboardView view,
        IDashboardService dashboardService,
        IAuthManager authManager)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _dashboardService = dashboardService ?? throw new ArgumentNullException(nameof(dashboardService));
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
            _view.ErrorMessage = "Only users with the Admin role can access the Admin Dashboard.";
            return;
        }

        _isLoading = true;
        _view.IsLoading = true;

        try
        {
            AdminDashboardResponse? dashboard = null;
            var success = await ExecuteApiAsync(
                apiCall: async () => { dashboard = await _dashboardService.GetAdminDashboardAsync(); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success && dashboard is not null)
            {
                _view.DisplayDashboard(dashboard);
                if (dashboard.Applications is null || dashboard.Applications.Count == 0)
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
