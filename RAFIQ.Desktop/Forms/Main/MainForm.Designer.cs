#nullable enable
using RAFIQ.Desktop.Theme;

namespace RAFIQ.Desktop.Forms.Main;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Panel pnlHeaderBorder = null!;
    private AntdUI.Label lblBrand = null!;
    private AntdUI.Label lblWelcomeUser = null!;
    private AntdUI.Button btnLogout = null!;
    private Panel pnlContent = null!;
    private AntdUI.Panel pnlWelcomeCard = null!;
    private AntdUI.Label lblCenterTitle = null!;
    private AntdUI.Label lblEmailInfo = null!;
    private AntdUI.Label lblPhaseNotice = null!;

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
        pnlHeader = new Panel();
        pnlHeaderBorder = new Panel();
        lblBrand = new AntdUI.Label();
        lblWelcomeUser = new AntdUI.Label();
        btnLogout = new AntdUI.Button();
        pnlContent = new Panel();
        pnlWelcomeCard = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius, shadow: 2);
        lblCenterTitle = new AntdUI.Label();
        lblEmailInfo = new AntdUI.Label();
        lblPhaseNotice = new AntdUI.Label();
        pnlHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlWelcomeCard.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = RafiqTheme.Surface;
        pnlHeader.Controls.Add(lblBrand);
        pnlHeader.Controls.Add(lblWelcomeUser);
        pnlHeader.Controls.Add(btnLogout);
        pnlHeader.Controls.Add(pnlHeaderBorder);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(960, 66);
        pnlHeader.TabIndex = 0;

        // pnlHeaderBorder
        pnlHeaderBorder.BackColor = RafiqTheme.Border;
        pnlHeaderBorder.Dock = DockStyle.Bottom;
        pnlHeaderBorder.Height = 1;
        pnlHeaderBorder.Name = "pnlHeaderBorder";

        // lblBrand
        lblBrand.AutoSize = true;
        lblBrand.Font = RafiqTheme.BrandFont;
        lblBrand.ForeColor = RafiqTheme.Primary;
        lblBrand.Location = new Point(24, 18);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(165, 30);
        lblBrand.TabIndex = 0;
        lblBrand.Text = "RAFIQ Desktop";

        // lblWelcomeUser
        lblWelcomeUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblWelcomeUser.Font = RafiqTheme.BodyFont;
        lblWelcomeUser.ForeColor = RafiqTheme.TextPrimary;
        lblWelcomeUser.Location = new Point(540, 21);
        lblWelcomeUser.Name = "lblWelcomeUser";
        lblWelcomeUser.Size = new Size(280, 24);
        lblWelcomeUser.TabIndex = 1;
        lblWelcomeUser.Text = "Welcome";
        lblWelcomeUser.TextAlign = ContentAlignment.MiddleRight;

        // btnLogout
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.Font = RafiqTheme.BodyBoldFont;
        btnLogout.Location = new Point(836, 16);
        btnLogout.Name = "btnLogout";
        btnLogout.Radius = RafiqTheme.ControlRadius;
        btnLogout.Size = new Size(96, 34);
        btnLogout.TabIndex = 2;
        btnLogout.Text = "Logout";
        btnLogout.Type = AntdUI.TTypeMini.Default;

        // pnlContent
        pnlContent.BackColor = RafiqTheme.Canvas;
        pnlContent.Controls.Add(pnlWelcomeCard);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 66);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(960, 534);
        pnlContent.TabIndex = 1;

        // pnlWelcomeCard
        pnlWelcomeCard.Anchor = AnchorStyles.None;
        pnlWelcomeCard.Controls.Add(lblCenterTitle);
        pnlWelcomeCard.Controls.Add(lblEmailInfo);
        pnlWelcomeCard.Controls.Add(lblPhaseNotice);
        pnlWelcomeCard.Location = new Point(160, 157);
        pnlWelcomeCard.Name = "pnlWelcomeCard";
        pnlWelcomeCard.Padding = new Padding(24);
        pnlWelcomeCard.Size = new Size(640, 220);
        pnlWelcomeCard.TabIndex = 0;

        // lblCenterTitle
        lblCenterTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        lblCenterTitle.ForeColor = RafiqTheme.TextPrimary;
        lblCenterTitle.Location = new Point(24, 36);
        lblCenterTitle.Name = "lblCenterTitle";
        lblCenterTitle.Size = new Size(592, 44);
        lblCenterTitle.TabIndex = 0;
        lblCenterTitle.Text = "Welcome to RAFIQ";
        lblCenterTitle.TextAlign = ContentAlignment.MiddleCenter;

        // lblEmailInfo
        lblEmailInfo.Font = new Font("Segoe UI", 11F);
        lblEmailInfo.ForeColor = RafiqTheme.TextSecondary;
        lblEmailInfo.Location = new Point(24, 92);
        lblEmailInfo.Name = "lblEmailInfo";
        lblEmailInfo.Size = new Size(592, 28);
        lblEmailInfo.TabIndex = 1;
        lblEmailInfo.Text = "You are logged in";
        lblEmailInfo.TextAlign = ContentAlignment.MiddleCenter;

        // lblPhaseNotice
        lblPhaseNotice.Font = RafiqTheme.BodyFont;
        lblPhaseNotice.ForeColor = RafiqTheme.TextMuted;
        lblPhaseNotice.Location = new Point(24, 138);
        lblPhaseNotice.Name = "lblPhaseNotice";
        lblPhaseNotice.Size = new Size(592, 24);
        lblPhaseNotice.TabIndex = 2;
        lblPhaseNotice.Text = "Phase 1 Authentication Shell — Course & Batch modules will be added in Phase 2+.";
        lblPhaseNotice.TextAlign = ContentAlignment.MiddleCenter;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = RafiqTheme.Canvas;
        ClientSize = new Size(960, 600);
        Controls.Add(pnlContent);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(720, 480);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "RAFIQ Desktop";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlWelcomeCard.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        ResumeLayout(false);
    }
}
