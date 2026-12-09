using Microsoft.Extensions.DependencyInjection;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Navigation;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.Auth;

public partial class LoginForm : Form, ILoginView
{
    private readonly IAuthManager _authManager;
    private readonly IServiceProvider _serviceProvider;
    private readonly IRoleRouter _roleRouter;
    private readonly LoginPresenter _presenter;
    private bool _passwordVisible;

    public LoginForm(
        IAccountService accountService,
        IAuthManager authManager,
        IServiceProvider serviceProvider,
        IRoleRouter roleRouter)
    {
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _roleRouter = roleRouter ?? throw new ArgumentNullException(nameof(roleRouter));

        InitializeComponent();
        _presenter = new LoginPresenter(this, accountService, authManager);

        txtEmail.TextChanged += (_, _) =>
        {
            lblEmailError.Text = string.Empty;
            txtEmail.Status = AntdUI.TType.None;
        };
        txtPassword.TextChanged += (_, _) =>
        {
            lblPasswordError.Text = string.Empty;
            txtPassword.Status = AntdUI.TType.None;
        };
        btnLogin.Click += (_, e) => LoginRequested?.Invoke(this, e);
        lnkRegister.Click += (_, e) => RegisterRequested?.Invoke(this, e);
        btnTogglePassword.Click += OnTogglePasswordClick;
    }

    public string Email => txtEmail.Text;
    public string Password => txtPassword.Text;

    public string ErrorMessage
    {
        set
        {
            lblGeneralError.Text = value;
            pnlGeneralError.Visible = !string.IsNullOrWhiteSpace(value);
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

    public bool IsLoading
    {
        set
        {
            btnLogin.Enabled = !value;
            btnLogin.Loading = value;
            btnLogin.Text = value ? "Signing in..." : "Login";
            txtEmail.Enabled = !value;
            txtPassword.Enabled = !value;
            btnTogglePassword.Enabled = !value;
            lnkRegister.Enabled = !value;
            UseWaitCursor = value;
        }
    }

    public event EventHandler? LoginRequested;
    public event EventHandler? RegisterRequested;

    public void ShowMainForm()
    {
        Hide();

        var mainForm = _roleRouter.CreateMainForm();
        mainForm.FormClosed += (_, _) =>
        {
            if (!_authManager.IsAuthenticated)
            {
                ResetForm();
                Show();
            }
            else
            {
                Close();
            }
        };

        mainForm.Show();
    }

    public void ShowRegisterForm()
    {
        Hide();

        using var registerForm = _serviceProvider.GetRequiredService<RegisterForm>();
        var result = registerForm.ShowDialog(this);

        if (result == DialogResult.OK && _authManager.IsAuthenticated)
        {
            ShowMainForm();
        }
        else
        {
            ResetForm();
            Show();
        }
    }

    private void ResetForm()
    {
        txtPassword.Text = string.Empty;
        lblEmailError.Text = string.Empty;
        lblPasswordError.Text = string.Empty;
        lblGeneralError.Text = string.Empty;
        pnlGeneralError.Visible = false;
        txtEmail.Status = AntdUI.TType.None;
        txtPassword.Status = AntdUI.TType.None;
        _passwordVisible = false;
        txtPassword.UseSystemPasswordChar = true;
        btnTogglePassword.Text = "Show";
    }

    private void OnTogglePasswordClick(object? sender, EventArgs e)
    {
        _passwordVisible = !_passwordVisible;
        txtPassword.UseSystemPasswordChar = !_passwordVisible;
        btnTogglePassword.Text = _passwordVisible ? "Hide" : "Show";
    }
}
