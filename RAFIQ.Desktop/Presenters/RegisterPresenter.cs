using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Core.Validators;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class RegisterPresenter : PresenterBase
{
    private readonly IRegisterView _view;
    private readonly IAccountService _accountService;
    private readonly IAuthManager _authManager;
    private bool _isSubmitting;

    public RegisterPresenter(
        IRegisterView view,
        IAccountService accountService,
        IAuthManager authManager)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _accountService = accountService ?? throw new ArgumentNullException(nameof(accountService));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));

        _view.RegisterRequested += OnRegisterRequested;
        _view.LoginRequested += OnLoginRequested;
    }

    private async void OnRegisterRequested(object? sender, EventArgs e)
    {
        if (_isSubmitting)
            return;

        ClearErrors();

        var userName = _view.UserName.Trim();
        var email = _view.Email.Trim();
        var phone = _view.PhoneNumber.Trim();
        var password = _view.Password;
        var confirmPassword = _view.ConfirmPassword;

        var isValid = true;

        if (string.IsNullOrWhiteSpace(userName))
        {
            _view.UserNameError = "Full name is required.";
            isValid = false;
        }

        var emailResult = EmailValidator.Validate(email);
        if (!emailResult.IsValid)
        {
            _view.EmailError = emailResult.Error ?? string.Empty;
            isValid = false;
        }

        var phoneResult = PhoneValidator.Validate(phone);
        if (!phoneResult.IsValid)
        {
            _view.PhoneError = phoneResult.Error ?? string.Empty;
            isValid = false;
        }

        var passwordResult = PasswordValidator.Validate(password);
        if (!passwordResult.IsValid)
        {
            _view.PasswordError = passwordResult.Error ?? string.Empty;
            isValid = false;
        }

        if (string.IsNullOrEmpty(confirmPassword))
        {
            _view.ConfirmPasswordError = "Please confirm your password.";
            isValid = false;
        }
        else if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
        {
            _view.ConfirmPasswordError = "Passwords do not match.";
            isValid = false;
        }

        if (!isValid)
            return;

        _isSubmitting = true;
        _view.IsLoading = true;

        try
        {
            bool emailExists = false;
            bool phoneExists = false;

            var availabilityChecked = await ExecuteApiAsync(
                apiCall: async () =>
                {
                    emailExists = await _accountService.EmailExistsAsync(email);
                    phoneExists = await _accountService.PhoneNumberExistsAsync(phone);
                },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (!availabilityChecked)
                return;

            var hasDuplicate = false;
            if (emailExists)
            {
                _view.EmailError = "This email is already registered.";
                hasDuplicate = true;
            }

            if (phoneExists)
            {
                _view.PhoneError = "This phone number is already registered.";
                hasDuplicate = true;
            }

            if (hasDuplicate)
                return;

            UserResponse? response = null;
            var dto = new RegisterDTO
            {
                UserName = userName,
                Email = email,
                PhoneNumber = phone,
                Password = password,
                ConfirmPassword = confirmPassword
            };

            var registered = await ExecuteApiAsync(
                apiCall: async () => { response = await _accountService.RegisterAsync(dto); },
                setGeneralError: msg => _view.ErrorMessage = msg,
                setFieldErrors: ApplyFieldErrors);

            if (registered && response is not null)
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

    private void OnLoginRequested(object? sender, EventArgs e)
    {
        if (_isSubmitting)
            return;

        _view.ShowLoginForm();
    }

    private void ClearErrors()
    {
        _view.ErrorMessage = string.Empty;
        _view.UserNameError = string.Empty;
        _view.EmailError = string.Empty;
        _view.PhoneError = string.Empty;
        _view.PasswordError = string.Empty;
        _view.ConfirmPasswordError = string.Empty;
    }

    private void ApplyFieldErrors(IReadOnlyDictionary<string, string[]> errors)
    {
        foreach (var (field, messages) in errors)
        {
            var joined = string.Join(" ", messages);
            if (field.Equals("userName", StringComparison.OrdinalIgnoreCase))
                _view.UserNameError = joined;
            else if (field.Equals("email", StringComparison.OrdinalIgnoreCase))
                _view.EmailError = joined;
            else if (field.Equals("phoneNumber", StringComparison.OrdinalIgnoreCase))
                _view.PhoneError = joined;
            else if (field.Equals("password", StringComparison.OrdinalIgnoreCase))
                _view.PasswordError = joined;
            else if (field.Equals("confirmPassword", StringComparison.OrdinalIgnoreCase))
                _view.ConfirmPasswordError = joined;
            else
                _view.ErrorMessage = joined;
        }
    }
}

