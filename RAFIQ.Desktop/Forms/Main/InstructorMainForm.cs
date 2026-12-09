using RAFIQ.Core.Constants;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Navigation;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.UserControls;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.Main;

public class InstructorMainForm : Form, IDashboardView
{
    private readonly DashboardWorkspaceControl _workspace;
    private readonly DashboardPresenter _presenter;

    public InstructorMainForm(IAuthManager authManager, IServiceProvider serviceProvider)
    {
        ClientSize = new Size(1060, 680);
        MinimumSize = new Size(820, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "RAFIQ Desktop — Instructor Dashboard";

        _workspace = new DashboardWorkspaceControl();
        _workspace.LogoutRequested += (_, e) => LogoutRequested?.Invoke(this, e);
        _workspace.NavigationRequested += (_, key) => NavigationRequested?.Invoke(this, key);
        Controls.Add(_workspace);

        var items = RoleNavigationCatalog.GetItemsForUser(authManager);
        _presenter = new DashboardPresenter(
            this,
            authManager,
            items,
            isRestricted: false,
            key => DashboardContentFactory.Create(serviceProvider, key));
    }

    public event EventHandler? LogoutRequested;
    public event EventHandler<string>? NavigationRequested;

    public void SetUserHeader(string userName, string email, IReadOnlyCollection<string> roles)
        => _workspace.SetUserInfo(userName, email, roles);

    public void ShowRestrictedBanner(bool visible)
        => _workspace.ShowRestrictedBanner(visible);

    public void SetNavigationItems(IEnumerable<NavItemDefinition> items)
        => _workspace.SetNavigationItems(items);

    public void SetActiveSection(string key, string title, string description)
        => _workspace.SetActiveSection(key, title, description);

    public void SetContentControl(Control control)
        => _workspace.SetContentControl(control);

    public void CloseAfterLogout() => Close();
}
