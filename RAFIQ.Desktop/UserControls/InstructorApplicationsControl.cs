using Microsoft.Extensions.DependencyInjection;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Forms.Instructor;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.UserControls;

public class InstructorApplicationsControl : UserControl, IApplicationListView
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ApplicationListPresenter _presenter;

    private readonly AntdUI.Select _cmbStatusFilter;
    private readonly AntdUI.Button _btnRefresh;
    private readonly AntdUI.Button _btnViewDetails;
    private readonly DataGridView _grid;
    private readonly AntdUI.Label _lblStatus;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;

    private IReadOnlyList<ApplicationResponse> _allApplications = Array.Empty<ApplicationResponse>();

    public event EventHandler? LoadRequested;
    public event EventHandler<int>? ApplicationSelected;

    public InstructorApplicationsControl(
        IInstructorApplicationService applicationService,
        IAuthManager authManager,
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        Dock = DockStyle.Fill;
        BackColor = RafiqTheme.Surface;

        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = RafiqTheme.Surface,
            Padding = new Padding(0, 2, 0, 10)
        };

        var lblFilter = new AntdUI.Label
        {
            AutoSize = true,
            Location = new Point(0, 9),
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Status:"
        };

        _cmbStatusFilter = new AntdUI.Select
        {
            Location = new Point(56, 2),
            Size = new Size(148, 34),
            Radius = RafiqTheme.ControlRadius,
            Font = RafiqTheme.BodyFont
        };
        _cmbStatusFilter.Items.AddRange(["All", "Pending", "Approved", "Rejected"]);
        _cmbStatusFilter.SelectedIndex = 0;
        _cmbStatusFilter.SelectedIndexChanged += (_, _) => ApplyFilter();

        _btnRefresh = new AntdUI.Button
        {
            Font = RafiqTheme.BodyBoldFont,
            Location = new Point(214, 2),
            Size = new Size(96, 34),
            Radius = RafiqTheme.ControlRadius,
            Text = "Refresh",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default
        };
        _btnRefresh.Click += (_, e) => LoadRequested?.Invoke(this, e);

        _btnViewDetails = new AntdUI.Button
        {
            Font = RafiqTheme.BodyBoldFont,
            Location = new Point(320, 2),
            Size = new Size(124, 34),
            Radius = RafiqTheme.ControlRadius,
            Text = "View Details",
            Cursor = Cursors.Hand,
            Enabled = false,
            Type = AntdUI.TTypeMini.Primary
        };
        _btnViewDetails.Click += (_, _) => OpenSelectedApplication();

        topBar.Controls.Add(lblFilter);
        topBar.Controls.Add(_cmbStatusFilter);
        topBar.Controls.Add(_btnRefresh);
        topBar.Controls.Add(_btnViewDetails);

        _pnlError = new AntdUI.Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            Back = Color.FromArgb(254, 242, 242),
            BorderColor = Color.FromArgb(254, 202, 202),
            BorderWidth = 1F,
            Radius = RafiqTheme.ControlRadius,
            Padding = new Padding(12, 6, 12, 6),
            Margin = new Padding(0, 0, 0, 8),
            Visible = false
        };

        _lblError = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(254, 242, 242),
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.ErrorRed,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _pnlError.Controls.Add(_lblError);

        var gridCard = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius);
        gridCard.Dock = DockStyle.Fill;
        gridCard.Padding = new Padding(2);

        _lblStatus = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        _grid = new DataGridView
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
        RafiqTheme.StyleDataGridView(_grid);

        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", FillWeight = 45, MinimumWidth = 54 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "InstructorId", HeaderText = "Applicant ID", FillWeight = 100, MinimumWidth = 120 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "JobRole", HeaderText = "Job Role", FillWeight = 120, MinimumWidth = 150 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "WorkPreference", HeaderText = "Preference", FillWeight = 80, MinimumWidth = 98 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ApplicationStauts", HeaderText = "Status", FillWeight = 80, MinimumWidth = 96 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "CreatedAt", HeaderText = "Submitted", FillWeight = 105, MinimumWidth = 132 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ResumeURL", HeaderText = "Resume URL", FillWeight = 130, MinimumWidth = 150 });

        _grid.SelectionChanged += (_, _) => _btnViewDetails.Enabled = GetSelectedApplicationId().HasValue;
        _grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
                OpenSelectedApplication();
        };

        gridCard.Controls.Add(_grid);
        gridCard.Controls.Add(_lblStatus);

        Controls.Add(gridCard);
        Controls.Add(_pnlError);
        Controls.Add(topBar);

        _presenter = new ApplicationListPresenter(this, applicationService, authManager);
        ApplicationSelected += (_, appId) => ShowApplicationDetails(appId);
        Load += (_, e) => LoadRequested?.Invoke(this, e);
    }

    public void SetApplications(IReadOnlyList<ApplicationResponse> applications)
    {
        _allApplications = applications ?? Array.Empty<ApplicationResponse>();
        ApplyFilter();
    }

    public string ErrorMessage
    {
        set
        {
            var hasError = !string.IsNullOrWhiteSpace(value);
            _lblError.Text = value;
            _pnlError.Visible = hasError;
            if (hasError)
            {
                _lblStatus.Visible = false;
                _grid.Visible = false;
            }
        }
    }

    public string EmptyMessage
    {
        set
        {
            _lblStatus.Text = value;
            var hasEmpty = !string.IsNullOrWhiteSpace(value);
            _lblStatus.Visible = hasEmpty;
            _grid.Visible = !hasEmpty;
        }
    }

    public bool IsLoading
    {
        set
        {
            _btnRefresh.Enabled = !value;
            _btnRefresh.Loading = value;
            _cmbStatusFilter.Enabled = !value;
            if (value)
            {
                _lblStatus.Text = "Loading instructor applications...";
                _lblStatus.Visible = true;
                _grid.Visible = false;
                _btnViewDetails.Enabled = false;
            }
            UseWaitCursor = value;
        }
    }

    private void ApplyFilter()
    {
        var selectedFilter = _cmbStatusFilter.SelectedValue?.ToString()
            ?? (_cmbStatusFilter.SelectedIndex >= 0 && _cmbStatusFilter.SelectedIndex < _cmbStatusFilter.Items.Count
                ? _cmbStatusFilter.Items[_cmbStatusFilter.SelectedIndex]?.ToString()
                : null)
            ?? "All";

        IEnumerable<ApplicationResponse> filtered = _allApplications;

        if (!string.Equals(selectedFilter, "All", StringComparison.OrdinalIgnoreCase) &&
            Enum.TryParse<ApplicationStauts>(selectedFilter, out var targetStatus))
        {
            filtered = _allApplications.Where(a => a.ApplicationStauts == targetStatus);
        }

        var list = filtered.ToList();
        _grid.Rows.Clear();
        foreach (var app in list)
        {
            _grid.Rows.Add(
                app.Id,
                app.InstructorId ?? "-",
                app.JobRole ?? "-",
                app.WorkPreference.ToString(),
                app.ApplicationStauts.ToString(),
                app.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                app.ResumeURL ?? "-");
        }

        if (list.Count == 0 && _allApplications.Count > 0)
        {
            _lblStatus.Text = $"No {selectedFilter.ToLowerInvariant()} applications found.";
            _lblStatus.Visible = true;
            _grid.Visible = false;
        }
        else if (list.Count > 0)
        {
            _lblStatus.Visible = false;
            _grid.Visible = true;
        }

        _btnViewDetails.Enabled = GetSelectedApplicationId().HasValue;
    }

    private int? GetSelectedApplicationId()
    {
        if (_grid.SelectedRows.Count == 0)
            return null;

        var cellValue = _grid.SelectedRows[0].Cells["Id"].Value;
        return cellValue is int id ? id : null;
    }

    private void OpenSelectedApplication()
    {
        var appId = GetSelectedApplicationId();
        if (appId.HasValue)
        {
            ApplicationSelected?.Invoke(this, appId.Value);
        }
    }

    private void ShowApplicationDetails(int applicationId)
    {
        using var detailsForm = ActivatorUtilities.CreateInstance<ApplicationDetailsForm>(_serviceProvider, applicationId);
        detailsForm.ShowDialog(FindForm());

        if (detailsForm.HasChanges)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
