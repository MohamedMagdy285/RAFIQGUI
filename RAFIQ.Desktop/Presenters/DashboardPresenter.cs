using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.UserControls;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class DashboardPresenter
{
    private readonly IDashboardView _view;
    private readonly IAuthManager _authManager;
    private readonly IReadOnlyList<NavItemDefinition> _navItems;
    private readonly Func<string, Control?>? _contentFactory;

    public DashboardPresenter(
        IDashboardView view,
        IAuthManager authManager,
        IReadOnlyList<NavItemDefinition> navItems,
        bool isRestricted,
        Func<string, Control?>? contentFactory = null)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));
        _navItems = navItems ?? throw new ArgumentNullException(nameof(navItems));
        _contentFactory = contentFactory;

        _view.LogoutRequested += OnLogoutRequested;
        _view.NavigationRequested += OnNavigationRequested;

        var user = _authManager.CurrentUser;
        _view.SetUserHeader(
            user?.UserName ?? "User",
            user?.Email ?? string.Empty,
            _authManager.Roles);

        _view.ShowRestrictedBanner(isRestricted);
        _view.SetNavigationItems(_navItems);

        if (_navItems.Count > 0)
        {
            ActivateItem(_navItems[0]);
        }
    }

    private void OnNavigationRequested(object? sender, string key)
    {
        var item = _navItems.FirstOrDefault(i =>
            string.Equals(i.Key, key, StringComparison.OrdinalIgnoreCase));

        if (item is not null)
        {
            ActivateItem(item);
        }
    }

    private void ActivateItem(NavItemDefinition item)
    {
        _view.SetActiveSection(item.Key, item.Label, item.Description);

        var content = _contentFactory?.Invoke(item.Key);
        if (content is not null)
        {
            _view.SetContentControl(content);
        }
    }

    private void OnLogoutRequested(object? sender, EventArgs e)
    {
        _authManager.ClearSession();
        _view.CloseAfterLogout();
    }
}
