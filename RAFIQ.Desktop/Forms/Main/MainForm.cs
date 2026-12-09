using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.Main;

public partial class MainForm : Form, IMainView
{
    private readonly MainPresenter _presenter;

    public MainForm(IAuthManager authManager)
    {
        InitializeComponent();
        _presenter = new MainPresenter(this, authManager);

        btnLogout.Click += (_, e) => LogoutRequested?.Invoke(this, e);
    }

    public string UserNameText
    {
        set => lblWelcomeUser.Text = $"Welcome, {value}";
    }

    public string EmailText
    {
        set => lblEmailInfo.Text = string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : $"You are logged in as {value}";
    }

    public event EventHandler? LogoutRequested;

    public void CloseAfterLogout()
    {
        Close();
    }
}

