using System.Globalization;
using System.Text;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.UserControls;

public class ReportsStatisticsControl : UserControl, IReportsStatisticsView
{
    private readonly ReportsStatisticsPresenter _presenter;

    private readonly AntdUI.Button _btnRefresh;
    private readonly AntdUI.Button _btnExportCsv;
    private readonly AntdUI.Label _lblLoading;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;
    private readonly AntdUI.Panel _pnlEmpty;
    private readonly AntdUI.Label _lblEmpty;
    private readonly Panel _contentHost;

    private readonly AntdUI.Label _lblTotalCoursesValue;
    private readonly AntdUI.Label _lblTotalBatchesValue;
    private readonly AntdUI.Label _lblCategoriesValue;
    private readonly AntdUI.Label _lblActiveBatchesValue;

    private readonly AntdUI.Chart _chartCoursesByCategory;
    private readonly AntdUI.Chart _chartBatchesByStatus;
    private readonly AntdUI.Chart _chartComparison;

    private readonly AntdUI.Label _lblCoursesSummaryMeta;
    private readonly AntdUI.Label _lblBatchesSummaryMeta;
    private readonly DataGridView _gridCoursesSummary;
    private readonly DataGridView _gridBatchesSummary;

    private ReportsStatisticsData? _lastData;

    private static readonly Color[] ChartPalette =
    [
        RafiqTheme.Primary,
        RafiqTheme.InstructorPurple,
        RafiqTheme.StudentGreen,
        RafiqTheme.RestrictedOrange,
        Color.FromArgb(14, 165, 233),
        Color.FromArgb(236, 72, 153)
    ];

    public event EventHandler? LoadRequested;

    public ReportsStatisticsControl(
        IOnlineCourseService courseService,
        IBatchService batchService)
    {
        ArgumentNullException.ThrowIfNull(courseService);
        ArgumentNullException.ThrowIfNull(batchService);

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
            Type = AntdUI.TTypeMini.Primary
        };
        _btnRefresh.Click += (_, e) => LoadRequested?.Invoke(this, e);

        _btnExportCsv = new AntdUI.Button
        {
            Location = new Point(118, 2),
            Size = new Size(124, 34),
            Radius = RafiqTheme.ControlRadius,
            Font = RafiqTheme.BodyBoldFont,
            Text = "Export CSV",
            Cursor = Cursors.Hand,
            Enabled = false,
            Type = AntdUI.TTypeMini.Default
        };
        _btnExportCsv.Click += OnExportCsvClicked;

        _lblLoading = new AntdUI.Label
        {
            Location = new Point(256, 8),
            AutoSize = true,
            Font = RafiqTheme.BodyFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Loading reports & statistics...",
            Visible = false
        };

        topBar.Controls.Add(_btnRefresh);
        topBar.Controls.Add(_btnExportCsv);
        topBar.Controls.Add(_lblLoading);

        // Error banner
        _pnlError = new AntdUI.Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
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

        // Empty state panel
        _pnlEmpty = RafiqTheme.CreateCardPanel(RafiqTheme.Canvas, RafiqTheme.CardRadius);
        _pnlEmpty.Dock = DockStyle.Top;
        _pnlEmpty.Height = 110;
        _pnlEmpty.Padding = new Padding(20);
        _pnlEmpty.Visible = false;
        _lblEmpty = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "No data available."
        };
        _pnlEmpty.Controls.Add(_lblEmpty);

        // Main scrollable content container
        _contentHost = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            BackColor = RafiqTheme.Surface
        };

        // 1. KPI Cards Row
        var kpiRow = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 116,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = RafiqTheme.Surface,
            Margin = new Padding(0, 0, 0, 14)
        };
        for (var i = 0; i < 4; i++)
            kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

        kpiRow.Controls.Add(CreateKpiCard("TOTAL COURSES", "C", RafiqTheme.Primary, out _lblTotalCoursesValue), 0, 0);
        kpiRow.Controls.Add(CreateKpiCard("TOTAL BATCHES", "B", RafiqTheme.InstructorPurple, out _lblTotalBatchesValue), 1, 0);
        kpiRow.Controls.Add(CreateKpiCard("COURSE CATEGORIES", "#", RafiqTheme.RestrictedOrange, out _lblCategoriesValue), 2, 0);
        kpiRow.Controls.Add(CreateKpiCard("ACTIVE BATCHES", "A", RafiqTheme.StudentGreen, out _lblActiveBatchesValue), 3, 0);

        // 2. Charts Row
        var chartsRow = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 320,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = RafiqTheme.Surface,
            Padding = new Padding(0, 10, 0, 10)
        };
        for (var i = 0; i < 3; i++)
            chartsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));

        chartsRow.Controls.Add(
            CreateChartCard("Courses by Category", AntdUI.TChartType.Bar, out _chartCoursesByCategory), 0, 0);
        chartsRow.Controls.Add(
            CreateChartCard("Batches by Status", AntdUI.TChartType.Doughnut, out _chartBatchesByStatus), 1, 0);
        chartsRow.Controls.Add(
            CreateChartCard("Courses vs Batches", AntdUI.TChartType.Bar, out _chartComparison), 2, 0);

        // 3. Basic Reports Section (Courses Summary + Batches Summary)
        var reportsRow = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 290,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = RafiqTheme.Surface,
            Padding = new Padding(0, 8, 0, 12)
        };
        reportsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        reportsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        _gridCoursesSummary = CreateSummaryGrid();
        _gridCoursesSummary.Columns.Add("Category", "Category");
        _gridCoursesSummary.Columns.Add("Courses", "Courses");
        _gridCoursesSummary.Columns.Add("AvgPrice", "Avg Price");

        _gridBatchesSummary = CreateSummaryGrid();
        _gridBatchesSummary.Columns.Add("Status", "Status");
        _gridBatchesSummary.Columns.Add("Batches", "Batches");
        _gridBatchesSummary.Columns.Add("Capacity", "Enrolled / Max");

        reportsRow.Controls.Add(
            CreateReportCard("Courses Summary", _gridCoursesSummary, out _lblCoursesSummaryMeta), 0, 0);
        reportsRow.Controls.Add(
            CreateReportCard("Batches Summary", _gridBatchesSummary, out _lblBatchesSummaryMeta), 1, 0);

        // Dock.Top stacking order: add bottom-most first
        _contentHost.Controls.Add(reportsRow);
        _contentHost.Controls.Add(chartsRow);
        _contentHost.Controls.Add(kpiRow);

        Controls.Add(_contentHost);
        Controls.Add(_pnlEmpty);
        Controls.Add(_pnlError);
        Controls.Add(topBar);

        _presenter = new ReportsStatisticsPresenter(this, courseService, batchService);
        Load += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    public bool IsLoading
    {
        set
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => IsLoading = value);
                return;
            }

            _lblLoading.Visible = value;
            _btnRefresh.Enabled = !value;
            _btnExportCsv.Enabled = !value && _lastData is not null;
        }
    }

    public string ErrorMessage
    {
        set
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => ErrorMessage = value);
                return;
            }

            var hasError = !string.IsNullOrWhiteSpace(value);
            _lblError.Text = value;
            _pnlError.Visible = hasError;
            if (hasError)
            {
                _pnlEmpty.Visible = false;
            }
        }
    }

    public void ShowEmptyState(string message)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => ShowEmptyState(message));
            return;
        }

        _lastData = null;
        _btnExportCsv.Enabled = false;
        _contentHost.Visible = false;
        _lblEmpty.Text = message;
        _pnlEmpty.Visible = true;
    }

    public void RenderReport(ReportsStatisticsData data)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => RenderReport(data));
            return;
        }

        _lastData = data;
        _pnlEmpty.Visible = false;
        _contentHost.Visible = true;
        _btnExportCsv.Enabled = true;

        // KPI Cards
        _lblTotalCoursesValue.Text = data.TotalCourses.ToString(CultureInfo.InvariantCulture);
        _lblTotalBatchesValue.Text = data.TotalBatches.ToString(CultureInfo.InvariantCulture);
        _lblCategoriesValue.Text = data.TotalCourseCategories.ToString(CultureInfo.InvariantCulture);
        _lblActiveBatchesValue.Text = data.TotalActiveBatches.ToString(CultureInfo.InvariantCulture);

        // Chart 1: Courses by Category
        _chartCoursesByCategory.Datasets.Clear();
        var catDataset = new AntdUI.ChartDataset
        {
            Label = "Courses",
            FillColor = RafiqTheme.Primary,
            BorderColor = RafiqTheme.PrimaryActive
        };
        for (var i = 0; i < data.CoursesByCategory.Count; i++)
        {
            var item = data.CoursesByCategory[i];
            catDataset.DataPoints.Add(new AntdUI.ChartDataPoint
            {
                Label = item.Label,
                X = i,
                Y = item.Count,
                Color = ChartPalette[i % ChartPalette.Length]
            });
        }
        _chartCoursesByCategory.AddDataset(catDataset);
        _chartCoursesByCategory.RefreshChart();

        // Chart 2: Batches by Status
        _chartBatchesByStatus.Datasets.Clear();
        var statusDataset = new AntdUI.ChartDataset { Label = "Batches" };
        for (var i = 0; i < data.BatchesByStatus.Count; i++)
        {
            var item = data.BatchesByStatus[i];
            statusDataset.DataPoints.Add(new AntdUI.ChartDataPoint
            {
                Label = item.StatusName,
                X = i,
                Y = item.Count,
                Color = ChartPalette[(i + 1) % ChartPalette.Length]
            });
        }
        _chartBatchesByStatus.AddDataset(statusDataset);
        _chartBatchesByStatus.RefreshChart();

        // Chart 3: Courses vs Batches Comparison
        _chartComparison.Datasets.Clear();
        var cmpDataset = new AntdUI.ChartDataset { Label = "Total Count" };
        cmpDataset.DataPoints.Add(new AntdUI.ChartDataPoint
        {
            Label = "Courses",
            X = 0,
            Y = data.TotalCourses,
            Color = RafiqTheme.Primary
        });
        cmpDataset.DataPoints.Add(new AntdUI.ChartDataPoint
        {
            Label = "Batches",
            X = 1,
            Y = data.TotalBatches,
            Color = RafiqTheme.InstructorPurple
        });
        _chartComparison.AddDataset(cmpDataset);
        _chartComparison.RefreshChart();

        // Courses Summary Grid
        _gridCoursesSummary.Rows.Clear();
        foreach (var cat in data.CoursesByCategory)
        {
            _gridCoursesSummary.Rows.Add(
                cat.Label,
                cat.Count.ToString(CultureInfo.InvariantCulture),
                cat.AveragePrice.ToString("0.00", CultureInfo.InvariantCulture));
        }
        _lblCoursesSummaryMeta.Text = $"Total Courses: {data.TotalCourses} across {data.TotalCourseCategories} categories";

        // Batches Summary Grid
        _gridBatchesSummary.Rows.Clear();
        foreach (var st in data.BatchesByStatus)
        {
            _gridBatchesSummary.Rows.Add(
                st.StatusName,
                st.Count.ToString(CultureInfo.InvariantCulture),
                $"{st.TotalCapacity} / {st.TotalMaxCapacity}");
        }
        _lblBatchesSummaryMeta.Text = $"Total Batches: {data.TotalBatches} ({data.TotalActiveBatches} active)";
    }

    private void OnExportCsvClicked(object? sender, EventArgs e)
    {
        if (_lastData is null)
            return;

        using var dlg = new SaveFileDialog
        {
            Title = "Export Reports & Statistics",
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            FileName = $"rafiq-reports-{DateTime.Now:yyyyMMdd-HHmm}.csv"
        };

        if (dlg.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        var sb = new StringBuilder();
        sb.AppendLine("Section,Metric,Count,Detail");
        sb.AppendLine($"Overview,Total Courses,{_lastData.TotalCourses},");
        sb.AppendLine($"Overview,Total Batches,{_lastData.TotalBatches},");
        sb.AppendLine($"Overview,Course Categories,{_lastData.TotalCourseCategories},");
        sb.AppendLine($"Overview,Active Batches,{_lastData.TotalActiveBatches},Available + OnGoing");

        foreach (var cat in _lastData.CoursesByCategory)
            sb.AppendLine($"Courses Summary,{cat.Label},{cat.Count},Avg Price: {cat.AveragePrice:0.00}");

        foreach (var st in _lastData.BatchesByStatus)
            sb.AppendLine($"Batches Summary,{st.StatusName},{st.Count},Capacity: {st.TotalCapacity}/{st.TotalMaxCapacity}");

        File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
    }

    private static AntdUI.Panel CreateKpiCard(string title, string badgeText, Color accent, out AntdUI.Label valueLabel)
    {
        var card = RafiqTheme.CreateCardPanel(RafiqTheme.Canvas, RafiqTheme.CardRadius);
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(0, 0, 10, 0);
        card.Padding = new Padding(14, 12, 14, 12);

        var badge = new AntdUI.Tag
        {
            Location = new Point(14, 12),
            Size = new Size(30, 26),
            Font = RafiqTheme.CaptionFont,
            BackColor = accent,
            ForeColor = Color.White,
            Text = badgeText
        };

        var lblTitle = new AntdUI.Label
        {
            Location = new Point(52, 16),
            Size = new Size(160, 20),
            Font = RafiqTheme.KpiTitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = title
        };

        valueLabel = new AntdUI.Label
        {
            Location = new Point(14, 48),
            Size = new Size(190, 40),
            Font = RafiqTheme.KpiValueFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "0"
        };

        card.Controls.Add(badge);
        card.Controls.Add(lblTitle);
        card.Controls.Add(valueLabel);
        return card;
    }

    private static AntdUI.Panel CreateChartCard(string title, AntdUI.TChartType chartType, out AntdUI.Chart chart)
    {
        var card = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius);
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(0, 0, 10, 0);
        card.Padding = new Padding(14, 12, 14, 12);

        var lblTitle = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 26,
            Font = RafiqTheme.SectionTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = title
        };

        chart = new AntdUI.Chart
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Surface,
            ChartType = chartType,
            ShowLegend = true,
            ShowGrid = chartType == AntdUI.TChartType.Bar,
            ShowAxes = chartType == AntdUI.TChartType.Bar
        };

        card.Controls.Add(chart);
        card.Controls.Add(lblTitle);
        return card;
    }

    private static AntdUI.Panel CreateReportCard(string title, DataGridView grid, out AntdUI.Label metaLabel)
    {
        var card = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius);
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(0, 0, 10, 0);
        card.Padding = new Padding(14, 12, 14, 12);

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = RafiqTheme.Surface
        };

        var lblTitle = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 24,
            Font = RafiqTheme.SectionTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = title
        };

        metaLabel = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.BodyFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Total: 0"
        };

        header.Controls.Add(metaLabel);
        header.Controls.Add(lblTitle);

        card.Controls.Add(grid);
        card.Controls.Add(header);
        return card;
    }

    private static DataGridView CreateSummaryGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        RafiqTheme.StyleDataGridView(grid);
        return grid;
    }
}
