using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class MainPresenter
{
    private readonly IMainView _view;
    private readonly IAuthManager _authManager;

    public MainPresenter(IMainView view, IAuthManager authManager)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));

        _view.LogoutRequested += OnLogoutRequested;

        LoadUserInfo();
    }

    private void LoadUserInfo()
    {
        var user = _authManager.CurrentUser;
        _view.UserNameText = user?.UserName ?? "User";
        _view.EmailText = user?.Email ?? string.Empty;
    }

    private void OnLogoutRequested(object? sender, EventArgs e)
    {
        _authManager.ClearSession();
        _view.CloseAfterLogout();
    }
}

