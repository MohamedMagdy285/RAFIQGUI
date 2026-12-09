using System.Diagnostics;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.UserControls;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.Batch;

public class BatchDetailsForm : Form, IBatchDetailsView
{
    private readonly BatchDetailsPresenter _presenter;

    private readonly Panel _header;
    private readonly AntdUI.Label _lblTitle;
    private readonly AntdUI.Label _lblMeta;
    private readonly Panel _infoScroll;
    private readonly AntdUI.Label _lblDescription;
    private readonly AntdUI.Label _lblDates;
    private readonly LinkLabel _lnkMaps;
    private readonly AntdUI.Label _lblLocation;
    private readonly AntdUI.Label _lblCapacityPrice;
    private readonly AntdUI.Label _lblIds;
    private readonly AntdUI.Label _lblThumbnail;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;
    private readonly AntdUI.Panel _pnlLoading;
    private readonly AntdUI.Label _lblLoading;
    private readonly AntdUI.Panel _detailsCard;
    private readonly ScheduleListControl _scheduleList;
    private readonly AntdUI.Button _btnEnroll;
    private readonly AntdUI.Button _btnBack;

    private string? _mapsUrl;
    private bool _hasDisplayedData;

    public event EventHandler? LoadRequested;
    public event EventHandler? EnrollClicked;
    public event EventHandler? BackRequested;

    public BatchDetailsForm(IBatchService batchService, IAuthManager authManager, int batchId)
    {
        ClientSize = new Size(760, 660);
        MinimumSize = new Size(640, 540);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = RafiqTheme.Canvas;
        Text = "Batch Details";

        _header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 82,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(24, 14, 24, 6)
        };
        _lblTitle = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 34,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.PageTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Batch Details"
        };
        _lblMeta = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.Primary,
            Text = string.Empty
        };
        _header.Controls.Add(_lblMeta);
        _header.Controls.Add(_lblTitle);

        var bottomBar = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            Padding = new Padding(24, 8, 24, 14),
            BackColor = RafiqTheme.Canvas
        };

        _btnBack = new AntdUI.Button
        {
            Dock = DockStyle.Left,
            Width = 108,
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Back",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default
        };
        _btnBack.Click += (_, e) => BackRequested?.Invoke(this, e);

        _btnEnroll = new AntdUI.Button
        {
            Dock = DockStyle.Right,
            Width = 170,
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Enroll in Batch",
            Cursor = Cursors.Hand,
            Visible = false,
            Type = AntdUI.TTypeMini.Success
        };
        _btnEnroll.Click += (_, e) => EnrollClicked?.Invoke(this, e);

        bottomBar.Controls.Add(_btnEnroll);
        bottomBar.Controls.Add(_btnBack);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(24, 4, 24, 12)
        };

        _pnlError = new AntdUI.Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            Back = Color.FromArgb(254, 242, 242),
            BorderColor = Color.FromArgb(254, 202, 202),
            BorderWidth = 1F,
            Radius = RafiqTheme.ControlRadius,
            Padding = new Padding(12, 6, 12, 6),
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

        _pnlLoading = new AntdUI.Panel
        {
            Dock = DockStyle.Top,
            Height = 40,
            Back = RafiqTheme.PrimarySoft,
            BorderColor = Color.FromArgb(191, 219, 254),
            BorderWidth = 1F,
            Radius = RafiqTheme.ControlRadius,
            Padding = new Padding(12, 4, 12, 4),
            Visible = false
        };
        _lblLoading = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.PrimarySoft,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.Primary,
            Text = "Loading batch details...",
            TextAlign = ContentAlignment.MiddleLeft
        };
        _pnlLoading.Controls.Add(_lblLoading);

        _detailsCard = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius);
        _detailsCard.Dock = DockStyle.Top;
        _detailsCard.Height = 220;
        _detailsCard.Padding = new Padding(18, 14, 18, 14);

        _infoScroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = RafiqTheme.Surface
        };
        _infoScroll.SizeChanged += (_, _) => LayoutInfoFields();

        _lblDescription = new AntdUI.Label
        {
            Location = new Point(0, 0),
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.BodyFont,
            ForeColor = RafiqTheme.TextPrimary
        };
        _lblDates = MakeDetailLabel(RafiqTheme.BodyFont, RafiqTheme.TextPrimary);
        _lblCapacityPrice = MakeDetailLabel(RafiqTheme.BodyBoldFont, RafiqTheme.TextPrimary);
        _lblLocation = MakeDetailLabel(RafiqTheme.BodyFont, RafiqTheme.TextPrimary);
        _lnkMaps = new LinkLabel
        {
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.BodyFont,
            LinkColor = RafiqTheme.PrimaryActive,
            ActiveLinkColor = RafiqTheme.Primary,
            VisitedLinkColor = RafiqTheme.Primary,
            AutoEllipsis = true,
            Visible = false
        };
        _lnkMaps.LinkClicked += OnMapsLinkClicked;
        _lblIds = MakeDetailLabel(RafiqTheme.CaptionFont, RafiqTheme.TextSecondary);
        _lblThumbnail = MakeDetailLabel(RafiqTheme.CaptionFont, RafiqTheme.TextSecondary);

        _infoScroll.Controls.AddRange(
        [
            _lblDescription, _lblDates, _lblCapacityPrice,
            _lblLocation, _lnkMaps, _lblIds, _lblThumbnail
        ]);
        _detailsCard.Controls.Add(_infoScroll);

        var spacer = new Panel
        {
            Dock = DockStyle.Top,
            Height = 12,
            BackColor = RafiqTheme.Canvas
        };

        var schedulePanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas
        };
        var lblScheduleHeader = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 28,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.SectionTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Batch Schedules"
        };
        _scheduleList = new ScheduleListControl();
        schedulePanel.Controls.Add(_scheduleList);
        schedulePanel.Controls.Add(lblScheduleHeader);

        body.Controls.Add(schedulePanel);
        body.Controls.Add(spacer);
        body.Controls.Add(_detailsCard);
        body.Controls.Add(_pnlLoading);
        body.Controls.Add(_pnlError);

        Controls.Add(body);
        Controls.Add(bottomBar);
        Controls.Add(_header);

        _presenter = new BatchDetailsPresenter(this, batchService, authManager, batchId);
        Load += (_, e) => LoadRequested?.Invoke(this, e);
    }

    public bool IsEnrollVisible
    {
        set => _btnEnroll.Visible = value;
    }

    public bool IsLoading
    {
        set
        {
            _lblLoading.Text = _hasDisplayedData
                ? "Processing enrollment..."
                : "Loading batch details...";
            _pnlLoading.Visible = value;
            _btnEnroll.Enabled = !value;
            UseWaitCursor = value;
        }
    }

    public string ErrorMessage
    {
        set
        {
            _lblError.Text = value;
            _pnlError.Visible = !string.IsNullOrWhiteSpace(value);
        }
    }

    public void DisplayBatch(BatchResponse batch)
    {
        _hasDisplayedData = true;
        Text = $"Batch Details — {batch.CourseTitle ?? $"#{batch.Id}"}";
        _lblTitle.Text = batch.CourseTitle ?? $"Batch #{batch.Id}";
        _lblMeta.Text = $"Round {batch.Round}  |  Status: {batch.BatchStatus}";
        _lblDescription.Text = string.IsNullOrWhiteSpace(batch.Description)
            ? "No description provided."
            : batch.Description;
        _lblDates.Text = $"Schedule Period: {batch.StartDate:yyyy-MM-dd} to {batch.EndDate:yyyy-MM-dd}";
        _lblCapacityPrice.Text = $"Price: {batch.Price:N2} EGP   |   Capacity: {batch.Capacity} / {batch.MaxCapacity}";
        _lblLocation.Text = $"Location: {batch.LocationName ?? "Not specified"}";

        _mapsUrl = batch.GoogleMapsURL;
        if (!string.IsNullOrWhiteSpace(_mapsUrl) &&
            Uri.TryCreate(_mapsUrl, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            _lnkMaps.Text = $"Open in Google Maps: {_mapsUrl}";
            _lnkMaps.Visible = true;
        }
        else
        {
            _lnkMaps.Visible = false;
        }

        _lblIds.Text = $"Batch ID: {batch.Id}   |   Category ID: {batch.CourseCategoryId}   |   Instructor ID: {batch.InstructorId ?? "-"}";
        _lblThumbnail.Text = $"Thumbnail: {batch.Thumbnail ?? "None"}";

        LayoutInfoFields();
        _scheduleList.SetSchedules(batch.BatchSchedules);
    }

    public bool ConfirmEnrollment(string prompt)
    {
        return MessageBox.Show(
            this,
            prompt,
            "Confirm Enrollment",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public void ShowInfoMessage(string message)
    {
        MessageBox.Show(this, message, "RAFIQ", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public void CloseDetails() => Close();

    private void LayoutInfoFields()
    {
        var headerWidth = Math.Max(280, ClientSize.Width - 48);
        var titleText = string.IsNullOrEmpty(_lblTitle.Text) ? " " : _lblTitle.Text;
        var titleMeasured = TextRenderer.MeasureText(
            titleText,
            _lblTitle.Font,
            new Size(headerWidth, 0),
            TextFormatFlags.WordBreak);
        _lblTitle.Height = Math.Max(34, titleMeasured.Height + 6);
        _header.Height = _lblTitle.Height + 48;
        _detailsCard.Height = ClientSize.Height <= 560 ? 168 : 220;

        _infoScroll.AutoScroll = false;
        var width = Math.Max(240, _infoScroll.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8);
        var y = 0;

        var descText = string.IsNullOrEmpty(_lblDescription.Text) ? " " : _lblDescription.Text;
        var descMeasured = TextRenderer.MeasureText(
            descText,
            _lblDescription.Font,
            new Size(width, 0),
            TextFormatFlags.WordBreak);
        _lblDescription.Location = new Point(0, y);
        _lblDescription.Size = new Size(width, Math.Max(22, descMeasured.Height + 6));
        y += _lblDescription.Height + 8;

        PlaceRow(_lblDates, width, 22, ref y);
        PlaceRow(_lblCapacityPrice, width, 22, ref y);
        PlaceRow(_lblLocation, width, 22, ref y);
        if (_lnkMaps.Visible)
            PlaceRow(_lnkMaps, width, 22, ref y);
        PlaceRow(_lblIds, width, 20, ref y);
        PlaceRow(_lblThumbnail, width, 20, ref y);
        _infoScroll.AutoScroll = true;
    }

    private static void PlaceRow(Control control, int width, int height, ref int y)
    {
        control.Location = new Point(0, y);
        control.Size = new Size(width, height);
        y += height + 6;
    }

    private static AntdUI.Label MakeDetailLabel(Font font, Color foreColor) => new()
    {
        BackColor = RafiqTheme.Surface,
        Font = font,
        ForeColor = foreColor
    };

    private void OnMapsLinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_mapsUrl))
            return;

        try
        {
            Process.Start(new ProcessStartInfo(_mapsUrl) { UseShellExecute = true });
        }
        catch
        {
            ShowInfoMessage("Unable to open the Google Maps link.");
        }
    }
}
