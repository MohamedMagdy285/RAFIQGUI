#nullable enable
using RAFIQ.Desktop.Theme;

namespace RAFIQ.Desktop.Forms.Auth;

partial class RegisterForm
{
    private System.ComponentModel.IContainer? components = null;

    private AntdUI.Panel pnlCard = null!;
    private AntdUI.Label lblTitle = null!;
    private AntdUI.Label lblSubtitle = null!;
    private AntdUI.Label lblUserName = null!;
    private AntdUI.Input txtUserName = null!;
    private AntdUI.Label lblUserNameError = null!;
    private AntdUI.Label lblEmail = null!;
    private AntdUI.Input txtEmail = null!;
    private AntdUI.Label lblEmailError = null!;
    private AntdUI.Label lblPhone = null!;
    private AntdUI.Input txtPhone = null!;
    private AntdUI.Label lblPhoneError = null!;
    private AntdUI.Label lblPassword = null!;
    private AntdUI.Input txtPassword = null!;
    private AntdUI.Button btnTogglePassword = null!;
    private AntdUI.Label lblPasswordError = null!;
    private AntdUI.Label lblConfirmPassword = null!;
    private AntdUI.Input txtConfirmPassword = null!;
    private AntdUI.Button btnToggleConfirmPassword = null!;
    private AntdUI.Label lblConfirmPasswordError = null!;
    private AntdUI.Panel pnlGeneralError = null!;
    private AntdUI.Label lblGeneralError = null!;
    private AntdUI.Button btnRegister = null!;
    private AntdUI.Button lnkLogin = null!;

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
        lblUserName = new AntdUI.Label();
        txtUserName = new AntdUI.Input();
        lblUserNameError = new AntdUI.Label();
        lblEmail = new AntdUI.Label();
        txtEmail = new AntdUI.Input();
        lblEmailError = new AntdUI.Label();
        lblPhone = new AntdUI.Label();
        txtPhone = new AntdUI.Input();
        lblPhoneError = new AntdUI.Label();
        lblPassword = new AntdUI.Label();
        txtPassword = new AntdUI.Input();
        btnTogglePassword = new AntdUI.Button();
        lblPasswordError = new AntdUI.Label();
        lblConfirmPassword = new AntdUI.Label();
        txtConfirmPassword = new AntdUI.Input();
        btnToggleConfirmPassword = new AntdUI.Button();
        lblConfirmPasswordError = new AntdUI.Label();
        pnlGeneralError = new AntdUI.Panel();
        lblGeneralError = new AntdUI.Label();
        btnRegister = new AntdUI.Button();
        lnkLogin = new AntdUI.Button();
        pnlCard.SuspendLayout();
        pnlGeneralError.SuspendLayout();
        SuspendLayout();

        // pnlCard
        pnlCard.Location = new Point(28, 24);
        pnlCard.Name = "pnlCard";
        pnlCard.Size = new Size(444, 652);
        pnlCard.TabIndex = 0;

        // lblTitle
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = RafiqTheme.Primary;
        lblTitle.Location = new Point(32, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(380, 36);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "RAFIQ";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // lblSubtitle
        lblSubtitle.Font = RafiqTheme.SubtitleFont;
        lblSubtitle.ForeColor = RafiqTheme.TextSecondary;
        lblSubtitle.Location = new Point(32, 56);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(380, 22);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Create your student account";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

        // lblUserName
        lblUserName.Font = RafiqTheme.BodyBoldFont;
        lblUserName.ForeColor = RafiqTheme.TextPrimary;
        lblUserName.Location = new Point(32, 90);
        lblUserName.Name = "lblUserName";
        lblUserName.Size = new Size(380, 20);
        lblUserName.TabIndex = 2;
        lblUserName.Text = "Full Name";

        // txtUserName
        txtUserName.Font = new Font("Segoe UI", 10F);
        txtUserName.Location = new Point(32, 112);
        txtUserName.Name = "txtUserName";
        txtUserName.PlaceholderText = "Enter your full name";
        txtUserName.Radius = RafiqTheme.ControlRadius;
        txtUserName.Size = new Size(380, 34);
        txtUserName.TabIndex = 3;

        // lblUserNameError
        lblUserNameError.Font = new Font("Segoe UI", 8.5F);
        lblUserNameError.ForeColor = RafiqTheme.ErrorRed;
        lblUserNameError.Location = new Point(32, 148);
        lblUserNameError.Name = "lblUserNameError";
        lblUserNameError.Size = new Size(380, 20);
        lblUserNameError.TabIndex = 4;

        // lblEmail
        lblEmail.Font = RafiqTheme.BodyBoldFont;
        lblEmail.ForeColor = RafiqTheme.TextPrimary;
        lblEmail.Location = new Point(32, 170);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(380, 20);
        lblEmail.TabIndex = 5;
        lblEmail.Text = "Email";

        // txtEmail
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.Location = new Point(32, 192);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "name@example.com";
        txtEmail.Radius = RafiqTheme.ControlRadius;
        txtEmail.Size = new Size(380, 34);
        txtEmail.TabIndex = 6;

        // lblEmailError
        lblEmailError.Font = new Font("Segoe UI", 8.5F);
        lblEmailError.ForeColor = RafiqTheme.ErrorRed;
        lblEmailError.Location = new Point(32, 228);
        lblEmailError.Name = "lblEmailError";
        lblEmailError.Size = new Size(380, 20);
        lblEmailError.TabIndex = 7;

        // lblPhone
        lblPhone.Font = RafiqTheme.BodyBoldFont;
        lblPhone.ForeColor = RafiqTheme.TextPrimary;
        lblPhone.Location = new Point(32, 250);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(380, 20);
        lblPhone.TabIndex = 8;
        lblPhone.Text = "Phone Number";

        // txtPhone
        txtPhone.Font = new Font("Segoe UI", 10F);
        txtPhone.Location = new Point(32, 272);
        txtPhone.Name = "txtPhone";
        txtPhone.PlaceholderText = "01012345678";
        txtPhone.Radius = RafiqTheme.ControlRadius;
        txtPhone.Size = new Size(380, 34);
        txtPhone.TabIndex = 9;

        // lblPhoneError
        lblPhoneError.Font = new Font("Segoe UI", 8.5F);
        lblPhoneError.ForeColor = RafiqTheme.ErrorRed;
        lblPhoneError.Location = new Point(32, 308);
        lblPhoneError.Name = "lblPhoneError";
        lblPhoneError.Size = new Size(380, 28);
        lblPhoneError.TabIndex = 10;

        // lblPassword
        lblPassword.Font = RafiqTheme.BodyBoldFont;
        lblPassword.ForeColor = RafiqTheme.TextPrimary;
        lblPassword.Location = new Point(32, 338);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(380, 20);
        lblPassword.TabIndex = 11;
        lblPassword.Text = "Password";

        // txtPassword
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(32, 360);
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "Create a strong password";
        txtPassword.Radius = RafiqTheme.ControlRadius;
        txtPassword.Size = new Size(310, 34);
        txtPassword.TabIndex = 12;
        txtPassword.UseSystemPasswordChar = true;

        // btnTogglePassword
        btnTogglePassword.Cursor = Cursors.Hand;
        btnTogglePassword.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        btnTogglePassword.Location = new Point(348, 360);
        btnTogglePassword.Name = "btnTogglePassword";
        btnTogglePassword.Radius = RafiqTheme.ControlRadius;
        btnTogglePassword.Size = new Size(64, 34);
        btnTogglePassword.TabIndex = 13;
        btnTogglePassword.TabStop = false;
        btnTogglePassword.Text = "Show";
        btnTogglePassword.Type = AntdUI.TTypeMini.Default;

        // lblPasswordError
        lblPasswordError.Font = new Font("Segoe UI", 8.5F);
        lblPasswordError.ForeColor = RafiqTheme.ErrorRed;
        lblPasswordError.Location = new Point(32, 396);
        lblPasswordError.Name = "lblPasswordError";
        lblPasswordError.Size = new Size(380, 32);
        lblPasswordError.TabIndex = 14;

        // lblConfirmPassword
        lblConfirmPassword.Font = RafiqTheme.BodyBoldFont;
        lblConfirmPassword.ForeColor = RafiqTheme.TextPrimary;
        lblConfirmPassword.Location = new Point(32, 430);
        lblConfirmPassword.Name = "lblConfirmPassword";
        lblConfirmPassword.Size = new Size(380, 20);
        lblConfirmPassword.TabIndex = 15;
        lblConfirmPassword.Text = "Confirm Password";

        // txtConfirmPassword
        txtConfirmPassword.Font = new Font("Segoe UI", 10F);
        txtConfirmPassword.Location = new Point(32, 452);
        txtConfirmPassword.Name = "txtConfirmPassword";
        txtConfirmPassword.PlaceholderText = "Re-enter your password";
        txtConfirmPassword.Radius = RafiqTheme.ControlRadius;
        txtConfirmPassword.Size = new Size(310, 34);
        txtConfirmPassword.TabIndex = 16;
        txtConfirmPassword.UseSystemPasswordChar = true;

        // btnToggleConfirmPassword
        btnToggleConfirmPassword.Cursor = Cursors.Hand;
        btnToggleConfirmPassword.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        btnToggleConfirmPassword.Location = new Point(348, 452);
        btnToggleConfirmPassword.Name = "btnToggleConfirmPassword";
        btnToggleConfirmPassword.Radius = RafiqTheme.ControlRadius;
        btnToggleConfirmPassword.Size = new Size(64, 34);
        btnToggleConfirmPassword.TabIndex = 17;
        btnToggleConfirmPassword.TabStop = false;
        btnToggleConfirmPassword.Text = "Show";
        btnToggleConfirmPassword.Type = AntdUI.TTypeMini.Default;

        // lblConfirmPasswordError
        lblConfirmPasswordError.Font = new Font("Segoe UI", 8.5F);
        lblConfirmPasswordError.ForeColor = RafiqTheme.ErrorRed;
        lblConfirmPasswordError.Location = new Point(32, 488);
        lblConfirmPasswordError.Name = "lblConfirmPasswordError";
        lblConfirmPasswordError.Size = new Size(380, 20);
        lblConfirmPasswordError.TabIndex = 18;

        // pnlGeneralError
        pnlGeneralError.Back = Color.FromArgb(254, 242, 242);
        pnlGeneralError.BorderColor = Color.FromArgb(254, 202, 202);
        pnlGeneralError.BorderWidth = 1F;
        pnlGeneralError.Controls.Add(lblGeneralError);
        pnlGeneralError.Location = new Point(32, 512);
        pnlGeneralError.Name = "pnlGeneralError";
        pnlGeneralError.Padding = new Padding(10, 4, 10, 4);
        pnlGeneralError.Radius = RafiqTheme.ControlRadius;
        pnlGeneralError.Size = new Size(380, 42);
        pnlGeneralError.TabIndex = 19;
        pnlGeneralError.Visible = false;

        // lblGeneralError
        lblGeneralError.Dock = DockStyle.Fill;
        lblGeneralError.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblGeneralError.ForeColor = RafiqTheme.ErrorRed;
        lblGeneralError.Name = "lblGeneralError";
        lblGeneralError.TextAlign = ContentAlignment.MiddleCenter;

        // btnRegister
        btnRegister.Cursor = Cursors.Hand;
        btnRegister.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnRegister.Location = new Point(32, 562);
        btnRegister.Name = "btnRegister";
        btnRegister.Radius = RafiqTheme.ControlRadius;
        btnRegister.Size = new Size(380, 40);
        btnRegister.TabIndex = 20;
        btnRegister.Text = "Create Account";
        btnRegister.Type = AntdUI.TTypeMini.Primary;

        // lnkLogin
        lnkLogin.BorderWidth = 0F;
        lnkLogin.Cursor = Cursors.Hand;
        lnkLogin.DefaultBack = Color.Transparent;
        lnkLogin.DefaultBorderColor = Color.Transparent;
        lnkLogin.ForeColor = RafiqTheme.Primary;
        lnkLogin.Font = RafiqTheme.BodyBoldFont;
        lnkLogin.Location = new Point(32, 610);
        lnkLogin.Name = "lnkLogin";
        lnkLogin.Radius = RafiqTheme.ControlRadius;
        lnkLogin.Size = new Size(380, 30);
        lnkLogin.TabIndex = 21;
        lnkLogin.Text = "Already have an account? Login";
        lnkLogin.Type = AntdUI.TTypeMini.Default;

        pnlCard.Controls.Add(lblTitle);
        pnlCard.Controls.Add(lblSubtitle);
        pnlCard.Controls.Add(lblUserName);
        pnlCard.Controls.Add(txtUserName);
        pnlCard.Controls.Add(lblUserNameError);
        pnlCard.Controls.Add(lblEmail);
        pnlCard.Controls.Add(txtEmail);
        pnlCard.Controls.Add(lblEmailError);
        pnlCard.Controls.Add(lblPhone);
        pnlCard.Controls.Add(txtPhone);
        pnlCard.Controls.Add(lblPhoneError);
        pnlCard.Controls.Add(lblPassword);
        pnlCard.Controls.Add(txtPassword);
        pnlCard.Controls.Add(btnTogglePassword);
        pnlCard.Controls.Add(lblPasswordError);
        pnlCard.Controls.Add(lblConfirmPassword);
        pnlCard.Controls.Add(txtConfirmPassword);
        pnlCard.Controls.Add(btnToggleConfirmPassword);
        pnlCard.Controls.Add(lblConfirmPasswordError);
        pnlCard.Controls.Add(pnlGeneralError);
        pnlCard.Controls.Add(btnRegister);
        pnlCard.Controls.Add(lnkLogin);

        // RegisterForm
        AcceptButton = btnRegister;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScroll = true;
        BackColor = RafiqTheme.Canvas;
        ClientSize = new Size(500, 700);
        Controls.Add(pnlCard);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "RegisterForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "RAFIQ — Create Account";
        pnlGeneralError.ResumeLayout(false);
        pnlCard.ResumeLayout(false);
        ResumeLayout(false);
    }
}
