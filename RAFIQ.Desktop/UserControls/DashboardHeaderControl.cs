using RAFIQ.Core.Constants;
using RAFIQ.Desktop.Theme;

namespace RAFIQ.Desktop.UserControls;

public class DashboardHeaderControl : UserControl
{
    private readonly AntdUI.Label _lblBrand;
    private readonly AntdUI.Label _lblUserInfo;
    private readonly FlowLayoutPanel _pnlRoleBadges;
    private readonly AntdUI.Button _btnLogout;

    public event EventHandler? LogoutRequested;

    public DashboardHeaderControl()
    {
        Dock = DockStyle.Top;
        Height = 66;
        BackColor = RafiqTheme.Surface;
        Padding = new Padding(20, 0, 20, 0);

        var bottomBorder = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = RafiqTheme.Border
        };

        _lblBrand = new AntdUI.Label
        {
            AutoSize = true,
            Font = RafiqTheme.BrandFont,
            ForeColor = RafiqTheme.Primary,
            Location = new Point(20, 18),
            Text = "RAFIQ Desktop"
        };

        _btnLogout = new AntdUI.Button
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Cursor = Cursors.Hand,
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Size = new Size(92, 34),
            Text = "Logout",
            Type = AntdUI.TTypeMini.Default
        };
        _btnLogout.Click += (_, e) => LogoutRequested?.Invoke(this, e);

        _lblUserInfo = new AntdUI.Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Font = RafiqTheme.BodyFont,
            ForeColor = RafiqTheme.TextPrimary,
            Size = new Size(320, 22),
            TextAlign = ContentAlignment.MiddleRight
        };

        _pnlRoleBadges = new FlowLayoutPanel
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Size = new Size(320, 26),
            BackColor = Color.Transparent
        };

        Controls.Add(_lblBrand);
        Controls.Add(_lblUserInfo);
        Controls.Add(_pnlRoleBadges);
        Controls.Add(_btnLogout);
        Controls.Add(bottomBorder);

        Resize += (_, _) => ArrangeRightControls();
        ArrangeRightControls();
    }

    public void SetUserInfo(string userName, string email, IReadOnlyCollection<string> roles)
    {
        var displayName = string.IsNullOrWhiteSpace(userName) ? "User" : userName;
        _lblUserInfo.Text = string.IsNullOrWhiteSpace(email)
            ? displayName
            : $"{displayName}  ({email})";

        _pnlRoleBadges.Controls.Clear();

        if (roles.Count == 0)
        {
            _pnlRoleBadges.Controls.Add(CreateRoleTag("Restricted", AntdUI.TTypeMini.Warn, null, null));
            return;
        }

        foreach (var role in roles)
        {
            var tag = role switch
            {
                AppRoles.Admin => CreateRoleTag(role, AntdUI.TTypeMini.Primary, null, null),
                AppRoles.Instructor => CreateRoleTag(
                    role,
                    AntdUI.TTypeMini.Default,
                    Color.FromArgb(245, 243, 255),
                    RafiqTheme.InstructorPurple),
                AppRoles.Student => CreateRoleTag(role, AntdUI.TTypeMini.Success, null, null),
                _ => CreateRoleTag(role, AntdUI.TTypeMini.Default, RafiqTheme.SurfaceSubtle, RafiqTheme.TextSecondary)
            };

            _pnlRoleBadges.Controls.Add(tag);
        }
    }

    private static AntdUI.Tag CreateRoleTag(string text, AntdUI.TTypeMini type, Color? backColor, Color? foreColor)
    {
        var tag = new AntdUI.Tag
        {
            AutoSize = true,
            BorderWidth = 1F,
            Font = RafiqTheme.CaptionFont,
            Height = 22,
            Margin = new Padding(6, 1, 0, 1),
            Radius = RafiqTheme.ControlRadius,
            Text = text,
            Type = type
        };

        if (backColor.HasValue)
            tag.BackColor = backColor.Value;

        if (foreColor.HasValue)
            tag.ForeColor = foreColor.Value;

        return tag;
    }

    private void ArrangeRightControls()
    {
        _btnLogout.Location = new Point(Width - _btnLogout.Width - 20, 16);
        _lblUserInfo.Location = new Point(_btnLogout.Left - _lblUserInfo.Width - 14, 9);
        _pnlRoleBadges.Location = new Point(_btnLogout.Left - _pnlRoleBadges.Width - 14, 34);
    }
}
