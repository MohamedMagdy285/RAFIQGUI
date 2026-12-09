namespace RAFIQ.Desktop.Views;

public interface ILoginView
{
    string Email { get; }
    string Password { get; }

    string ErrorMessage { set; }
    string EmailError { set; }
    string PasswordError { set; }
    bool IsLoading { set; }

    event EventHandler? LoginRequested;
    event EventHandler? RegisterRequested;

    void ShowMainForm();
    void ShowRegisterForm();
}

