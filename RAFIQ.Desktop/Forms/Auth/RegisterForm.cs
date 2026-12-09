using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.Auth;

public partial class RegisterForm : Form, IRegisterView
{
    private readonly RegisterPresenter _presenter;
    private bool _passwordVisible;
    private bool _confirmPasswordVisible;

    public RegisterForm(IAccountService accountService, IAuthManager authManager)
    {
        InitializeComponent();
        _presenter = new RegisterPresenter(this, accountService, authManager);

        txtUserName.TextChanged += (_, _) =>
        {
            lblUserNameError.Text = string.Empty;
            txtUserName.Status = AntdUI.TType.None;
        };
        txtEmail.TextChanged += (_, _) =>
        {
            lblEmailError.Text = string.Empty;
            txtEmail.Status = AntdUI.TType.None;
        };
        txtPhone.TextChanged += (_, _) =>
        {
            lblPhoneError.Text = string.Empty;
            txtPhone.Status = AntdUI.TType.None;
        };
        txtPassword.TextChanged += (_, _) =>
        {
            lblPasswordError.Text = string.Empty;
            txtPassword.Status = AntdUI.TType.None;
        };
        txtConfirmPassword.TextChanged += (_, _) =>
        {
            lblConfirmPasswordError.Text = string.Empty;
            txtConfirmPassword.Status = AntdUI.TType.None;
        };

        btnRegister.Click += (_, e) => RegisterRequested?.Invoke(this, e);
        lnkLogin.Click += (_, e) => LoginRequested?.Invoke(this, e);
        btnTogglePassword.Click += OnTogglePasswordClick;
        btnToggleConfirmPassword.Click += OnToggleConfirmPasswordClick;
    }

    public string UserName => txtUserName.Text;
    public string Email => txtEmail.Text;
    public string PhoneNumber => txtPhone.Text;
    public string Password => txtPassword.Text;
    public string ConfirmPassword => txtConfirmPassword.Text;

    public string ErrorMessage
    {
        set
        {
            lblGeneralError.Text = value;
            pnlGeneralError.Visible = !string.IsNullOrWhiteSpace(value);
        }
    }

    public string UserNameError
    {
        set
        {
            lblUserNameError.Text = value;
            txtUserName.Status = string.IsNullOrWhiteSpace(value)
                ? AntdUI.TType.None
                : AntdUI.TType.Error;
        }
    }

    public string EmailError
    {
        set
        {
            lblEmailError.Text = value;
            txtEmail.Status = string.IsNullOrWhiteSpace(value)
                ? AntdUI.TType.None
                : AntdUI.TType.Error;
        }
    }

    public string PhoneError
    {
        set
        {
            lblPhoneError.Text = value;
            txtPhone.Status = string.IsNullOrWhiteSpace(value)
                ? AntdUI.TType.None
                : AntdUI.TType.Error;
        }
    }

    public string PasswordError
    {
        set
        {
            lblPasswordError.Text = value;
            txtPassword.Status = string.IsNullOrWhiteSpace(value)
                ? AntdUI.TType.None
                : AntdUI.TType.Error;
        }
    }

    public string ConfirmPasswordError
    {
        set
        {
            lblConfirmPasswordError.Text = value;
            txtConfirmPassword.Status = string.IsNullOrWhiteSpace(value)
                ? AntdUI.TType.None
                : AntdUI.TType.Error;
        }
    }

    public bool IsLoading
    {
        set
        {
            btnRegister.Enabled = !value;
            btnRegister.Loading = value;
            btnRegister.Text = value ? "Creating Account..." : "Create Account";
            txtUserName.Enabled = !value;
            txtEmail.Enabled = !value;
            txtPhone.Enabled = !value;
            txtPassword.Enabled = !value;
            txtConfirmPassword.Enabled = !value;
            btnTogglePassword.Enabled = !value;
            btnToggleConfirmPassword.Enabled = !value;
            lnkLogin.Enabled = !value;
            UseWaitCursor = value;
        }
    }

    public event EventHandler? RegisterRequested;
    public event EventHandler? LoginRequested;

    public void ShowMainForm()
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    public void ShowLoginForm()
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void OnTogglePasswordClick(object? sender, EventArgs e)
    {
        _passwordVisible = !_passwordVisible;
        txtPassword.UseSystemPasswordChar = !_passwordVisible;
        btnTogglePassword.Text = _passwordVisible ? "Hide" : "Show";
    }

    private void OnToggleConfirmPasswordClick(object? sender, EventArgs e)
    {
        _confirmPasswordVisible = !_confirmPasswordVisible;
        txtConfirmPassword.UseSystemPasswordChar = !_confirmPasswordVisible;
        btnToggleConfirmPassword.Text = _confirmPasswordVisible ? "Hide" : "Show";
    }
}
