namespace RAFIQ.Desktop.Views;

public interface IRegisterView
{
    string UserName { get; }
    string Email { get; }
    string PhoneNumber { get; }
    string Password { get; }
    string ConfirmPassword { get; }

    string ErrorMessage { set; }
    string UserNameError { set; }
    string EmailError { set; }
    string PhoneError { set; }
    string PasswordError { set; }
    string ConfirmPasswordError { set; }
    bool IsLoading { set; }

    event EventHandler? RegisterRequested;
    event EventHandler? LoginRequested;

    void ShowMainForm();
    void ShowLoginForm();
}

