#nullable enable
using RAFIQ.Desktop.Theme;

namespace RAFIQ.Desktop.Forms.Auth;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;

    private AntdUI.Panel pnlCard = null!;
    private AntdUI.Label lblTitle = null!;
    private AntdUI.Label lblSubtitle = null!;
    private AntdUI.Label lblEmail = null!;
    private AntdUI.Input txtEmail = null!;
    private AntdUI.Label lblEmailError = null!;
    private AntdUI.Label lblPassword = null!;
    private AntdUI.Input txtPassword = null!;
    private AntdUI.Button btnTogglePassword = null!;
    private AntdUI.Label lblPasswordError = null!;
    private AntdUI.Panel pnlGeneralError = null!;
    private AntdUI.Label lblGeneralError = null!;
    private AntdUI.Button btnLogin = null!;
    private AntdUI.Button lnkRegister = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlCard = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius, shadow: 3);
        lblTitle = new AntdUI.Label();
        lblSubtitle = new AntdUI.Label();
        lblEmail = new AntdUI.Label();
        txtEmail = new AntdUI.Input();
        lblEmailError = new AntdUI.Label();
        lblPassword = new AntdUI.Label();
        txtPassword = new AntdUI.Input();
        btnTogglePassword = new AntdUI.Button();
        lblPasswordError = new AntdUI.Label();
        pnlGeneralError = new AntdUI.Panel();
        lblGeneralError = new AntdUI.Label();
        btnLogin = new AntdUI.Button();
        lnkRegister = new AntdUI.Button();
        pnlCard.SuspendLayout();
        pnlGeneralError.SuspendLayout();
        SuspendLayout();

        // pnlCard
        pnlCard.Location = new Point(28, 24);
        pnlCard.Name = "pnlCard";
        pnlCard.Size = new Size(424, 464);
        pnlCard.TabIndex = 0;

        // lblTitle
        lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTitle.ForeColor = RafiqTheme.Primary;
        lblTitle.Location = new Point(32, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(360, 40);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "RAFIQ";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // lblSubtitle
        lblSubtitle.Font = RafiqTheme.SubtitleFont;
        lblSubtitle.ForeColor = RafiqTheme.TextSecondary;
        lblSubtitle.Location = new Point(32, 64);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(360, 22);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Educational Platform — Sign in to continue";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

        // lblEmail
        lblEmail.Font = RafiqTheme.BodyBoldFont;
        lblEmail.ForeColor = RafiqTheme.TextPrimary;
        lblEmail.Location = new Point(32, 104);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(360, 20);
        lblEmail.TabIndex = 2;
        lblEmail.Text = "Email";

        // txtEmail
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.Location = new Point(32, 126);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "name@example.com";
        txtEmail.Radius = RafiqTheme.ControlRadius;
        txtEmail.Size = new Size(360, 36);
        txtEmail.TabIndex = 3;

        // lblEmailError
        lblEmailError.Font = new Font("Segoe UI", 8.5F);
        lblEmailError.ForeColor = RafiqTheme.ErrorRed;
        lblEmailError.Location = new Point(32, 165);
        lblEmailError.Name = "lblEmailError";
        lblEmailError.Size = new Size(360, 28);
        lblEmailError.TabIndex = 4;

        // lblPassword
        lblPassword.Font = RafiqTheme.BodyBoldFont;
        lblPassword.ForeColor = RafiqTheme.TextPrimary;
        lblPassword.Location = new Point(32, 196);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(360, 20);
        lblPassword.TabIndex = 5;
        lblPassword.Text = "Password";

        // txtPassword
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(32, 218);
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "Enter your password";
        txtPassword.Radius = RafiqTheme.ControlRadius;
        txtPassword.Size = new Size(290, 36);
        txtPassword.TabIndex = 6;
        txtPassword.UseSystemPasswordChar = true;

        // btnTogglePassword
        btnTogglePassword.Cursor = Cursors.Hand;
        btnTogglePassword.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        btnTogglePassword.Location = new Point(328, 218);
        btnTogglePassword.Name = "btnTogglePassword";
        btnTogglePassword.Radius = RafiqTheme.ControlRadius;
        btnTogglePassword.Size = new Size(64, 36);
        btnTogglePassword.TabIndex = 7;
        btnTogglePassword.TabStop = false;
        btnTogglePassword.Text = "Show";
        btnTogglePassword.Type = AntdUI.TTypeMini.Default;

        // lblPasswordError
        lblPasswordError.Font = new Font("Segoe UI", 8.5F);
        lblPasswordError.ForeColor = RafiqTheme.ErrorRed;
        lblPasswordError.Location = new Point(32, 257);
        lblPasswordError.Name = "lblPasswordError";
        lblPasswordError.Size = new Size(360, 32);
        lblPasswordError.TabIndex = 8;

        // pnlGeneralError
        pnlGeneralError.Back = Color.FromArgb(254, 242, 242);
        pnlGeneralError.BorderColor = Color.FromArgb(254, 202, 202);
        pnlGeneralError.BorderWidth = 1F;
        pnlGeneralError.Controls.Add(lblGeneralError);
        pnlGeneralError.Location = new Point(32, 292);
        pnlGeneralError.Name = "pnlGeneralError";
        pnlGeneralError.Padding = new Padding(10, 6, 10, 6);
        pnlGeneralError.Radius = RafiqTheme.ControlRadius;
        pnlGeneralError.Size = new Size(360, 46);
        pnlGeneralError.TabIndex = 9;
        pnlGeneralError.Visible = false;

        // lblGeneralError
        lblGeneralError.Dock = DockStyle.Fill;
        lblGeneralError.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        lblGeneralError.ForeColor = RafiqTheme.ErrorRed;
        lblGeneralError.Name = "lblGeneralError";
        lblGeneralError.TextAlign = ContentAlignment.MiddleCenter;

        // btnLogin
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnLogin.Location = new Point(32, 348);
        btnLogin.Name = "btnLogin";
        btnLogin.Radius = RafiqTheme.ControlRadius;
        btnLogin.Size = new Size(360, 40);
        btnLogin.TabIndex = 10;
        btnLogin.Text = "Login";
        btnLogin.Type = AntdUI.TTypeMini.Primary;

        // lnkRegister
        lnkRegister.BorderWidth = 0F;
        lnkRegister.Cursor = Cursors.Hand;
        lnkRegister.DefaultBack = Color.Transparent;
        lnkRegister.DefaultBorderColor = Color.Transparent;
        lnkRegister.ForeColor = RafiqTheme.Primary;
        lnkRegister.Font = RafiqTheme.BodyBoldFont;
        lnkRegister.Location = new Point(32, 402);
        lnkRegister.Name = "lnkRegister";
        lnkRegister.Radius = RafiqTheme.ControlRadius;
        lnkRegister.Size = new Size(360, 32);
        lnkRegister.TabIndex = 11;
        lnkRegister.Text = "Don't have an account? Create Account";
        lnkRegister.Type = AntdUI.TTypeMini.Default;

        pnlCard.Controls.Add(lblTitle);
        pnlCard.Controls.Add(lblSubtitle);
        pnlCard.Controls.Add(lblEmail);
        pnlCard.Controls.Add(txtEmail);
        pnlCard.Controls.Add(lblEmailError);
        pnlCard.Controls.Add(lblPassword);
        pnlCard.Controls.Add(txtPassword);
        pnlCard.Controls.Add(btnTogglePassword);
        pnlCard.Controls.Add(lblPasswordError);
        pnlCard.Controls.Add(pnlGeneralError);
        pnlCard.Controls.Add(btnLogin);
        pnlCard.Controls.Add(lnkRegister);

        // LoginForm
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = RafiqTheme.Canvas;
        ClientSize = new Size(480, 512);
        Controls.Add(pnlCard);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "RAFIQ — Login";
        pnlGeneralError.ResumeLayout(false);
        pnlCard.ResumeLayout(false);
        ResumeLayout(false);
    }
}
