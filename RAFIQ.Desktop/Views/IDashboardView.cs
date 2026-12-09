using RAFIQ.Desktop.UserControls;

namespace RAFIQ.Desktop.Views;

public interface IDashboardView
{
    void SetUserHeader(string userName, string email, IReadOnlyCollection<string> roles);
    void ShowRestrictedBanner(bool visible);
    void SetNavigationItems(IEnumerable<NavItemDefinition> items);
    void SetActiveSection(string key, string title, string description);
    void SetContentControl(Control control);
    void CloseAfterLogout();

    event EventHandler? LogoutRequested;
    event EventHandler<string>? NavigationRequested;
}

