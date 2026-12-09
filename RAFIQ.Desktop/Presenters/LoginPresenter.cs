using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Core.Validators;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class LoginPresenter : PresenterBase
{
    private readonly ILoginView _view;
    private readonly IAccountService _accountService;
    private readonly IAuthManager _authManager;
    private bool _isSubmitting;

    public LoginPresenter(
        ILoginView view,
        IAccountService accountService,
        IAuthManager authManager)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _accountService = accountService ?? throw new ArgumentNullException(nameof(accountService));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));

        _view.LoginRequested += OnLoginRequested;
        _view.RegisterRequested += OnRegisterRequested;
    }

    private async void OnLoginRequested(object? sender, EventArgs e)
    {
        if (_isSubmitting)
            return;

        ClearErrors();

        var email = _view.Email.Trim();
        var password = _view.Password;

        var emailResult = EmailValidator.Validate(email);
        var passwordResult = PasswordValidator.Validate(password);

        if (!emailResult.IsValid)
            _view.EmailError = emailResult.Error ?? string.Empty;

        if (!passwordResult.IsValid)
            _view.PasswordError = passwordResult.Error ?? string.Empty;

        if (!emailResult.IsValid || !passwordResult.IsValid)
            return;

        _isSubmitting = true;
        _view.IsLoading = true;

        try
        {
            UserResponse? response = null;
            var dto = new LoginDTO
            {
                Email = email,
                Password = password
            };

            var success = await ExecuteApiAsync(
                apiCall: async () => { response = await _accountService.LoginAsync(dto); },
                setGeneralError: msg => _view.ErrorMessage = msg,
                setFieldErrors: ApplyFieldErrors);

            if (success && response is not null)
            {
                _authManager.SetSession(response);
                _view.ShowMainForm();
            }
        }
        finally
        {
            _isSubmitting = false;
            _view.IsLoading = false;
        }
    }

    private void OnRegisterRequested(object? sender, EventArgs e)
    {
        if (_isSubmitting)
            return;

        _view.ShowRegisterForm();
    }

    private void ClearErrors()
    {
        _view.ErrorMessage = string.Empty;
        _view.EmailError = string.Empty;
        _view.PasswordError = string.Empty;
    }

    private void ApplyFieldErrors(IReadOnlyDictionary<string, string[]> errors)
    {
        foreach (var (field, messages) in errors)
        {
            var joined = string.Join(" ", messages);
            if (field.Equals("email", StringComparison.OrdinalIgnoreCase))
                _view.EmailError = joined;
            else if (field.Equals("password", StringComparison.OrdinalIgnoreCase))
                _view.PasswordError = joined;
            else
                _view.ErrorMessage = joined;
        }
    }
}

