using RAFIQ.Desktop.Theme;

namespace RAFIQ.Desktop.UserControls;

public sealed record NavItemDefinition(string Key, string Label, string Group, string Description);

public class DashboardWorkspaceControl : UserControl
{
    private readonly DashboardHeaderControl _header;
    private readonly Panel _sidebar;
    private readonly FlowLayoutPanel _navFlow;
    private readonly Panel _contentContainer;
    private readonly AntdUI.Panel _restrictedBanner;
    private readonly AntdUI.Label _lblRestrictedBanner;
    private readonly AntdUI.Label _lblSectionTitle;
    private readonly AntdUI.Label _lblSectionDescription;
    private readonly AntdUI.Panel _contentHost;

    private readonly Dictionary<string, AntdUI.Button> _navButtons = new(StringComparer.OrdinalIgnoreCase);
    private string? _activeKey;

    public event EventHandler? LogoutRequested;
    public event EventHandler<string>? NavigationRequested;

    public DashboardWorkspaceControl()
    {
        Dock = DockStyle.Fill;
        BackColor = RafiqTheme.Canvas;

        _header = new DashboardHeaderControl();
        _header.LogoutRequested += (_, e) => LogoutRequested?.Invoke(this, e);

        _sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 240,
            BackColor = RafiqTheme.SidebarBg,
            Padding = new Padding(10, 12, 10, 12)
        };

        _navFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent
        };
        _navFlow.SizeChanged += (_, _) => SyncNavWidths();
        _sidebar.Controls.Add(_navFlow);

        _contentContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(24, 18, 24, 24)
        };

        _restrictedBanner = new AntdUI.Panel
        {
            Dock = DockStyle.Top,
            Height = 62,
            Back = Color.FromArgb(255, 251, 235),
            BorderColor = Color.FromArgb(253, 230, 138),
            BorderWidth = 1F,
            Radius = RafiqTheme.ControlRadius,
            Padding = new Padding(14, 8, 14, 8),
            Margin = new Padding(0, 0, 0, 8),
            Visible = false
        };

        _lblRestrictedBanner = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = Color.FromArgb(146, 64, 14),
            TextAlign = ContentAlignment.MiddleLeft,
            Text = "Limited Access: Your account does not have a recognized role assigned (Student, Instructor, or Admin). Only general browsing and authenticated user actions are available."
        };
        _restrictedBanner.Controls.Add(_lblRestrictedBanner);

        var sectionHeaderPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 90,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(0, 4, 0, 8)
        };

        _lblSectionTitle = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 32,
            Font = RafiqTheme.PageTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Overview"
        };

        _lblSectionDescription = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            TextAlign = ContentAlignment.TopLeft,
            Text = string.Empty
        };

        sectionHeaderPanel.Controls.Add(_lblSectionDescription);
        sectionHeaderPanel.Controls.Add(_lblSectionTitle);

        _contentHost = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius);
        _contentHost.Dock = DockStyle.Fill;
        _contentHost.Padding = new Padding(20);

        _contentContainer.Controls.Add(_contentHost);
        _contentContainer.Controls.Add(sectionHeaderPanel);
        _contentContainer.Controls.Add(_restrictedBanner);

        Controls.Add(_contentContainer);
        Controls.Add(_sidebar);
        Controls.Add(_header);
    }

    public void SetUserInfo(string userName, string email, IReadOnlyCollection<string> roles)
    {
        _header.SetUserInfo(userName, email, roles);
    }

    public void ShowRestrictedBanner(bool visible)
    {
        _restrictedBanner.Visible = visible;
    }

    public void SetNavigationItems(IEnumerable<NavItemDefinition> items)
    {
        _navFlow.SuspendLayout();
        _navFlow.Controls.Clear();
        _navButtons.Clear();

        string? currentGroup = null;
        var itemWidth = GetNavItemWidth();

        foreach (var item in items)
        {
            if (_navButtons.ContainsKey(item.Key))
                continue;

            if (!string.Equals(currentGroup, item.Group, StringComparison.OrdinalIgnoreCase))
            {
                currentGroup = item.Group;
                _navFlow.Controls.Add(new AntdUI.Label
                {
                    Width = itemWidth,
                    Height = 28,
                    Padding = new Padding(10, 10, 8, 2),
                    Margin = Padding.Empty,
                    Font = RafiqTheme.CaptionFont,
                    ForeColor = RafiqTheme.SidebarGroupText,
                    Text = currentGroup.ToUpperInvariant()
                });
            }

            var btn = new AntdUI.Button
            {
                Width = itemWidth,
                Height = 38,
                BorderWidth = 0F,
                Radius = RafiqTheme.ControlRadius,
                Font = RafiqTheme.BodyFont,
                ForeColor = RafiqTheme.SidebarText,
                DefaultBack = Color.Transparent,
                DefaultBorderColor = Color.Transparent,
                BackHover = RafiqTheme.SidebarHover,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                Text = "  " + item.Label,
                Tag = item.Key,
                Margin = new Padding(0, 2, 0, 2),
                Type = AntdUI.TTypeMini.Default
            };
            btn.Click += (_, _) => NavigationRequested?.Invoke(this, item.Key);

            _navButtons[item.Key] = btn;
            _navFlow.Controls.Add(btn);
        }

        _navFlow.ResumeLayout(true);
        SyncNavWidths();
    }

    private int GetNavItemWidth()
    {
        var available = _navFlow.ClientSize.Width;
        return available > 0 ? Math.Max(150, available - 4) : 210;
    }

    private void SyncNavWidths()
    {
        var targetWidth = GetNavItemWidth();
        foreach (Control child in _navFlow.Controls)
        {
            if (child.Width != targetWidth)
                child.Width = targetWidth;
        }
    }

    public void SetActiveSection(string key, string title, string description)
    {
        _activeKey = key;
        _lblSectionTitle.Text = title;
        _lblSectionDescription.Text = description;

        foreach (var (itemKey, button) in _navButtons)
        {
            var isActive = string.Equals(itemKey, _activeKey, StringComparison.OrdinalIgnoreCase);
            if (isActive)
            {
                button.Type = AntdUI.TTypeMini.Primary;
                button.DefaultBack = RafiqTheme.PrimaryActive;
                button.BackHover = RafiqTheme.PrimaryActive;
                button.ForeColor = Color.White;
                button.Font = RafiqTheme.BodyBoldFont;
            }
            else
            {
                button.Type = AntdUI.TTypeMini.Default;
                button.DefaultBack = Color.Transparent;
                button.BackHover = RafiqTheme.SidebarHover;
                button.ForeColor = RafiqTheme.SidebarText;
                button.Font = RafiqTheme.BodyFont;
            }
        }

        _contentHost.Controls.Clear();
        _contentHost.Controls.Add(new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = $"{title}\n\n{description}",
            TextAlign = ContentAlignment.MiddleCenter
        });
    }

    public void SetContentControl(Control control)
    {
        ArgumentNullException.ThrowIfNull(control);
        control.Dock = DockStyle.Fill;
        _contentHost.Controls.Clear();
        _contentHost.Controls.Add(control);
    }
}
