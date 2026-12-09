namespace RAFIQ.Desktop.Views;

public interface IMainView
{
    string UserNameText { set; }
    string EmailText { set; }

    event EventHandler? LogoutRequested;

    void CloseAfterLogout();
}

