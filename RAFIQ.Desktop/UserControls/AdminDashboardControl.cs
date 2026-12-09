using Microsoft.Extensions.DependencyInjection;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Forms.Instructor;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.UserControls;

public class AdminDashboardControl : UserControl, IAdminDashboardView
{
    private readonly IServiceProvider _serviceProvider;
    private readonly AdminDashboardPresenter _presenter;

    private readonly AntdUI.Button _btnRefresh;
    private readonly AntdUI.Label _lblLoading;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;
    private readonly AntdUI.Label _lblProfileName;
    private readonly AntdUI.Label _lblProfileMeta;
    private readonly AntdUI.Label _lblTotalUsersValue;
    private readonly AntdUI.Label _lblOnlineEnrollmentsValue;
    private readonly AntdUI.Label _lblBatchEnrollmentsValue;
    private readonly AntdUI.Label _lblPendingAppsValue;
    private readonly DataGridView _gridApplications;
    private readonly AntdUI.Label _lblEmpty;

    public event EventHandler? LoadRequested;

    public AdminDashboardControl(
        IDashboardService dashboardService,
        IAuthManager authManager,
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        Dock = DockStyle.Fill;
        AutoScroll = true;
        BackColor = RafiqTheme.Surface;
        Padding = new Padding(4);

        // Top action bar
        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = RafiqTheme.Surface,
            Padding = new Padding(0, 2, 0, 10)
        };

        _btnRefresh = new AntdUI.Button
        {
            Location = new Point(0, 2),
            Size = new Size(108, 34),
            Radius = RafiqTheme.ControlRadius,
            Font = RafiqTheme.BodyBoldFont,
            Text = "Refresh",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default
        };
        _btnRefresh.Click += (_, e) => LoadRequested?.Invoke(this, e);

        _lblLoading = new AntdUI.Label
        {
            Location = new Point(120, 8),
            AutoSize = true,
            Font = RafiqTheme.BodyFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Loading dashboard...",
            Visible = false
        };

        topBar.Controls.Add(_btnRefresh);
        topBar.Controls.Add(_lblLoading);

        // Error banner
        _pnlError = new AntdUI.Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            Back = Color.FromArgb(254, 242, 242),
            BorderColor = Color.FromArgb(254, 202, 202),
            BorderWidth = 1F,
            Radius = RafiqTheme.ControlRadius,
            Padding = new Padding(14, 8, 14, 8),
            Margin = new Padding(0, 0, 0, 10),
            Visible = false
        };

        _lblError = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.ErrorRed,
            TextAlign = ContentAlignment.MiddleLeft,
            Text = string.Empty
        };
        _pnlError.Controls.Add(_lblError);

        // Admin profile card
        var profilePanel = RafiqTheme.CreateCardPanel(RafiqTheme.SurfaceSubtle, RafiqTheme.CardRadius);
        profilePanel.Dock = DockStyle.Top;
        profilePanel.Height = 96;
        profilePanel.MinimumSize = new Size(0, 96);
        profilePanel.Padding = new Padding(16, 10, 16, 10);

        _lblProfileName = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 26,
            Font = RafiqTheme.SectionTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Admin Profile"
        };

        _lblProfileMeta = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.BodyFont,
            ForeColor = RafiqTheme.TextSecondary,
            TextAlign = ContentAlignment.TopLeft,
            Text = "-"
        };

        profilePanel.Controls.Add(_lblProfileMeta);
        profilePanel.Controls.Add(_lblProfileName);

        // Statistics cards row
        var statsTable = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 128,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = RafiqTheme.Surface,
            Padding = new Padding(0, 10, 0, 10)
        };
        statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

        statsTable.Controls.Add(CreateStatCard("Total Users", RafiqTheme.AdminBlue, out _lblTotalUsersValue), 0, 0);
        statsTable.Controls.Add(CreateStatCard("Online Enrollments", RafiqTheme.StudentGreen, out _lblOnlineEnrollmentsValue), 1, 0);
        statsTable.Controls.Add(CreateStatCard("Batch Enrollments", RafiqTheme.InstructorPurple, out _lblBatchEnrollmentsValue), 2, 0);
        statsTable.Controls.Add(CreateStatCard("Pending Applications", RafiqTheme.RestrictedOrange, out _lblPendingAppsValue, isLast: true), 3, 0);

        // Applications section
        var appsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            MinimumSize = new Size(0, 220),
            BackColor = RafiqTheme.Surface,
            Padding = new Padding(0, 6, 0, 0)
        };

        var lblAppsHeader = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 32,
            Font = RafiqTheme.SectionTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Instructor Applications"
        };

        var gridCard = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius);
        gridCard.Dock = DockStyle.Fill;
        gridCard.Padding = new Padding(2);

        _lblEmpty = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        _gridApplications = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ScrollBars = ScrollBars.Both,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };
        RafiqTheme.StyleDataGridView(_gridApplications);

        _gridApplications.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", FillWeight = 45, MinimumWidth = 54 });
        _gridApplications.Columns.Add(new DataGridViewTextBoxColumn { Name = "InstructorId", HeaderText = "Applicant ID", FillWeight = 100, MinimumWidth = 120 });
        _gridApplications.Columns.Add(new DataGridViewTextBoxColumn { Name = "JobRole", HeaderText = "Job Role", FillWeight = 120, MinimumWidth = 150 });
        _gridApplications.Columns.Add(new DataGridViewTextBoxColumn { Name = "WorkPreference", HeaderText = "Preference", FillWeight = 80, MinimumWidth = 96 });
        _gridApplications.Columns.Add(new DataGridViewTextBoxColumn { Name = "ApplicationStauts", HeaderText = "Status", FillWeight = 80, MinimumWidth = 96 });
        _gridApplications.Columns.Add(new DataGridViewTextBoxColumn { Name = "CreatedAt", HeaderText = "Submitted", FillWeight = 105, MinimumWidth = 132 });
        _gridApplications.Columns.Add(new DataGridViewTextBoxColumn { Name = "ResumeURL", HeaderText = "Resume URL", FillWeight = 130, MinimumWidth = 150 });
        _gridApplications.CellDoubleClick += OnApplicationDoubleClick;

        gridCard.Controls.Add(_gridApplications);
        gridCard.Controls.Add(_lblEmpty);

        appsPanel.Controls.Add(gridCard);
        appsPanel.Controls.Add(lblAppsHeader);

        Controls.Add(appsPanel);
        Controls.Add(statsTable);
        Controls.Add(profilePanel);
        Controls.Add(_pnlError);
        Controls.Add(topBar);

        _presenter = new AdminDashboardPresenter(this, dashboardService, authManager);
        Load += (_, e) => LoadRequested?.Invoke(this, e);
    }

    public bool IsLoading
    {
        set
        {
            _btnRefresh.Enabled = !value;
            _btnRefresh.Loading = value;
            _lblLoading.Visible = value;
            UseWaitCursor = value;
        }
    }

    public string ErrorMessage
    {
        set
        {
            _lblError.Text = string.IsNullOrWhiteSpace(value) ? string.Empty : $"Dashboard Error: {value}";
            _pnlError.Visible = !string.IsNullOrWhiteSpace(value);
        }
    }

    public string EmptyMessage
    {
        set
        {
            _lblEmpty.Text = value;
            var hasEmpty = !string.IsNullOrWhiteSpace(value);
            _lblEmpty.Visible = hasEmpty;
            _gridApplications.Visible = !hasEmpty;
        }
    }

    public void DisplayDashboard(AdminDashboardResponse dashboard)
    {
        ArgumentNullException.ThrowIfNull(dashboard);

        _lblProfileName.Text = string.IsNullOrWhiteSpace(dashboard.UserName)
            ? "Admin Profile"
            : dashboard.UserName;

        _lblProfileMeta.Text =
            $"ID: {dashboard.Id ?? "-"}   |   Email: {dashboard.Email ?? "-"}   |   Phone: {dashboard.PhoneNumber ?? "-"}";

        _lblTotalUsersValue.Text = dashboard.TotalUsers.ToString();
        _lblOnlineEnrollmentsValue.Text = dashboard.TotalOnlineEnrollment.ToString();
        _lblBatchEnrollmentsValue.Text = dashboard.TotalBatchEnrollment.ToString();
        _lblPendingAppsValue.Text = dashboard.TotalPendingApplication.ToString();

        _gridApplications.Rows.Clear();
        if (dashboard.Applications is not null)
        {
            foreach (var app in dashboard.Applications)
            {
                _gridApplications.Rows.Add(
                    app.Id,
                    app.InstructorId ?? "-",
                    app.JobRole ?? "-",
                    app.WorkPreference.ToString(),
                    app.ApplicationStauts.ToString(),
                    app.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                    app.ResumeURL ?? "-");
            }
        }

        var hasApps = _gridApplications.Rows.Count > 0;
        _gridApplications.Visible = hasApps;
        _lblEmpty.Visible = !hasApps;
    }

    private static AntdUI.Panel CreateStatCard(string title, Color accentColor, out AntdUI.Label valueLabel, bool isLast = false)
    {
        var card = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius, shadow: 2);
        card.Dock = DockStyle.Fill;
        card.Margin = isLast ? new Padding(0) : new Padding(0, 0, 10, 0);
        card.Padding = new Padding(10, 8, 8, 8);

        var accent = new Panel
        {
            Dock = DockStyle.Left,
            Width = 4,
            BackColor = accentColor
        };

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Surface,
            Padding = new Padding(8, 0, 0, 0)
        };

        var lblTitle = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 36,
            Font = RafiqTheme.KpiTitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            TextAlign = ContentAlignment.TopLeft,
            Text = title
        };

        valueLabel = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.KpiValueFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "0",
            TextAlign = ContentAlignment.MiddleLeft
        };

        content.Controls.Add(valueLabel);
        content.Controls.Add(lblTitle);

        card.Controls.Add(content);
        card.Controls.Add(accent);
        return card;
    }

    private void OnApplicationDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (_gridApplications.Rows[e.RowIndex].Cells["Id"].Value is not int appId)
            return;

        using var detailsForm = ActivatorUtilities.CreateInstance<ApplicationDetailsForm>(_serviceProvider, appId);
        detailsForm.ShowDialog(FindForm());

        if (detailsForm.HasChanges)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
