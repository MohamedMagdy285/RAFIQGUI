using Microsoft.Extensions.DependencyInjection;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.OnlineCourse;

public class CourseDetailsForm : Form, ICourseDetailsView
{
    private readonly IServiceProvider _serviceProvider;
    private readonly CourseDetailsPresenter _presenter;

    private readonly Panel _header;
    private readonly AntdUI.Label _lblTitle;
    private readonly AntdUI.Label _lblStatusPrice;
    private readonly Panel _infoScroll;
    private readonly AntdUI.Label _lblDescription;
    private readonly AntdUI.Label _lblDates;
    private readonly AntdUI.Label _lblIds;
    private readonly AntdUI.Label _lblThumbnail;
    private readonly AntdUI.Panel _pnlNote;
    private readonly AntdUI.Label _lblSectionsNote;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;
    private readonly AntdUI.Panel _pnlLoading;
    private readonly AntdUI.Label _lblLoading;
    private readonly AntdUI.Button _btnWatchLessonVideo;
    private readonly AntdUI.Button _btnEnroll;
    private readonly AntdUI.Button _btnBack;

    private bool _hasDisplayedData;

    public event EventHandler? LoadRequested;
    public event EventHandler? EnrollClicked;
    public event EventHandler? WatchLessonVideoRequested;
    public event EventHandler? BackRequested;

    public CourseDetailsForm(
        IOnlineCourseService courseService,
        IAuthManager authManager,
        IServiceProvider serviceProvider,
        int courseId)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        ClientSize = new Size(720, 520);
        MinimumSize = new Size(600, 440);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = RafiqTheme.Canvas;
        Text = "Online Course Details";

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
            Text = "Online Course Details"
        };
        _lblStatusPrice = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.Primary,
            Text = string.Empty
        };
        _header.Controls.Add(_lblStatusPrice);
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

        var rightActions = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            BackColor = RafiqTheme.Canvas,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };

        _btnEnroll = new AntdUI.Button
        {
            Size = new Size(166, 38),
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Enroll in Course",
            Cursor = Cursors.Hand,
            Visible = false,
            Margin = Padding.Empty,
            Type = AntdUI.TTypeMini.Success
        };
        _btnEnroll.Click += (_, e) => EnrollClicked?.Invoke(this, e);

        _btnWatchLessonVideo = new AntdUI.Button
        {
            Size = new Size(176, 38),
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Watch Lesson Video",
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0),
            Type = AntdUI.TTypeMini.Primary
        };
        _btnWatchLessonVideo.Click += (_, e) => WatchLessonVideoRequested?.Invoke(this, e);

        rightActions.Controls.Add(_btnEnroll);
        rightActions.Controls.Add(_btnWatchLessonVideo);

        bottomBar.Controls.Add(rightActions);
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
            Text = "Loading course details...",
            TextAlign = ContentAlignment.MiddleLeft
        };
        _pnlLoading.Controls.Add(_lblLoading);

        var detailsCard = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius);
        detailsCard.Dock = DockStyle.Fill;
        detailsCard.Padding = new Padding(20, 16, 20, 16);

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
        _lblIds = MakeDetailLabel(RafiqTheme.CaptionFont, RafiqTheme.TextSecondary);
        _lblThumbnail = MakeDetailLabel(RafiqTheme.CaptionFont, RafiqTheme.TextSecondary);

        _pnlNote = new AntdUI.Panel
        {
            Back = RafiqTheme.SurfaceSubtle,
            BorderColor = RafiqTheme.Border,
            BorderWidth = 1F,
            Radius = RafiqTheme.ControlRadius,
            Padding = new Padding(12, 8, 12, 8)
        };
        _lblSectionsNote = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.SurfaceSubtle,
            Font = RafiqTheme.BodyFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Note: Course sections and lessons are not returned by GET /api/OnlineCourse/course/{id}. Use 'Watch Lesson Video' below if you have a Lesson ID."
        };
        _pnlNote.Controls.Add(_lblSectionsNote);

        _infoScroll.Controls.AddRange(
        [
            _lblDescription, _lblDates, _lblIds, _lblThumbnail, _pnlNote
        ]);
        detailsCard.Controls.Add(_infoScroll);

        body.Controls.Add(detailsCard);
        body.Controls.Add(_pnlLoading);
        body.Controls.Add(_pnlError);

        Controls.Add(body);
        Controls.Add(bottomBar);
        Controls.Add(_header);

        _presenter = new CourseDetailsPresenter(this, courseService, authManager, courseId);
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
                : "Loading course details...";
            _pnlLoading.Visible = value;
            _btnEnroll.Enabled = !value;
            _btnWatchLessonVideo.Enabled = !value;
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

    public void DisplayCourse(OnlineCourseResponse course)
    {
        _hasDisplayedData = true;
        Text = $"Course Details — {course.Title ?? $"#{course.Id}"}";
        _lblTitle.Text = course.Title ?? $"Course #{course.Id}";
        _lblStatusPrice.Text = $"Status: {course.OnlineCourseStatus}   |   Price: {course.OnlineCoursePrice:N2} EGP";
        _lblDescription.Text = string.IsNullOrWhiteSpace(course.Description)
            ? "No description provided."
            : course.Description;
        _lblDates.Text = course.UpdatedAt.HasValue
            ? $"Created: {course.CreatedAt:yyyy-MM-dd}   |   Updated: {course.UpdatedAt.Value:yyyy-MM-dd}"
            : $"Created: {course.CreatedAt:yyyy-MM-dd}";
        _lblIds.Text = $"Course ID: {course.Id}   |   Category ID: {course.CourseCategoryId}   |   Instructor ID: {course.InstructorId ?? "-"}";
        _lblThumbnail.Text = $"Thumbnail: {course.Thumbnail ?? "None"}";

        LayoutInfoFields();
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

    public void OpenLessonVideoForm()
    {
        using var form = _serviceProvider.GetRequiredService<LessonVideoForm>();
        form.ShowDialog(this);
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
        _lblDescription.Size = new Size(width, Math.Max(24, descMeasured.Height + 8));
        y += _lblDescription.Height + 10;

        PlaceRow(_lblDates, width, 22, ref y);
        PlaceRow(_lblIds, width, 20, ref y);
        PlaceRow(_lblThumbnail, width, 20, ref y);

        y += 6;
        var noteMeasured = TextRenderer.MeasureText(
            _lblSectionsNote.Text,
            _lblSectionsNote.Font,
            new Size(Math.Max(200, width - 24), 0),
            TextFormatFlags.WordBreak);
        _pnlNote.Location = new Point(0, y);
        _pnlNote.Size = new Size(width, Math.Max(48, noteMeasured.Height + 20));
        _infoScroll.AutoScroll = true;
    }

    private static void PlaceRow(Control control, int width, int height, ref int y)
    {
        control.Location = new Point(0, y);
        control.Size = new Size(width, height);
        y += height + 8;
    }

    private static AntdUI.Label MakeDetailLabel(Font font, Color foreColor) => new()
    {
        BackColor = RafiqTheme.Surface,
        Font = font,
        ForeColor = foreColor
    };
}
