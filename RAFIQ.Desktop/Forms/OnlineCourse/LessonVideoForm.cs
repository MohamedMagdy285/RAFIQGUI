using System.Diagnostics;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.OnlineCourse;

public class LessonVideoForm : Form, ILessonVideoView
{
    private readonly LessonVideoPresenter _presenter;

    private readonly AntdUI.Input _txtLessonId;
    private readonly AntdUI.Button _btnFetch;
    private readonly AntdUI.Input _txtVideoResult;
    private readonly AntdUI.Button _btnOpenBrowser;
    private readonly AntdUI.Button _btnClose;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;

    public event EventHandler? FetchVideoRequested;
    public event EventHandler? OpenInBrowserRequested;
    public event EventHandler? CloseRequested;

    public LessonVideoForm(IOnlineCourseService courseService, IAuthManager authManager)
    {
        ClientSize = new Size(600, 410);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = RafiqTheme.Canvas;
        Text = "Lesson Video";

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 74,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(24, 14, 24, 6)
        };
        var lblHeaderTitle = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 34,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.PageTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Lesson Video"
        };
        var lblHeaderSub = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Fetch a lesson video URL by ID and launch it in your browser."
        };
        header.Controls.Add(lblHeaderSub);
        header.Controls.Add(lblHeaderTitle);

        var footer = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(24, 8, 24, 14)
        };
        _btnClose = new AntdUI.Button
        {
            Dock = DockStyle.Left,
            Width = 108,
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Close",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default
        };
        _btnClose.Click += (_, e) => CloseRequested?.Invoke(this, e);

        _btnOpenBrowser = new AntdUI.Button
        {
            Dock = DockStyle.Right,
            Width = 186,
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Open in Browser",
            Cursor = Cursors.Hand,
            Enabled = false,
            Type = AntdUI.TTypeMini.Success
        };
        _btnOpenBrowser.Click += (_, e) => OpenInBrowserRequested?.Invoke(this, e);

        footer.Controls.Add(_btnOpenBrowser);
        footer.Controls.Add(_btnClose);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(24, 4, 24, 12)
        };

        var card = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius);
        card.Dock = DockStyle.Fill;
        card.Padding = new Padding(20);

        var fieldsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Surface
        };

        fieldsPanel.Controls.Add(new AntdUI.Label
        {
            Location = new Point(0, 4),
            Size = new Size(200, 20),
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Lesson ID *"
        });

        _txtLessonId = new AntdUI.Input
        {
            Location = new Point(0, 26),
            Size = new Size(340, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "Enter Lesson ID (e.g. 1)"
        };
        fieldsPanel.Controls.Add(_txtLessonId);

        _btnFetch = new AntdUI.Button
        {
            Location = new Point(352, 26),
            Size = new Size(160, 34),
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Get Video",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Primary
        };
        _btnFetch.Click += (_, e) => FetchVideoRequested?.Invoke(this, e);
        fieldsPanel.Controls.Add(_btnFetch);

        fieldsPanel.Controls.Add(new AntdUI.Label
        {
            Location = new Point(0, 74),
            Size = new Size(240, 20),
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Video URL / Response"
        });

        _txtVideoResult = new AntdUI.Input
        {
            Location = new Point(0, 96),
            Size = new Size(512, 76),
            Multiline = true,
            ReadOnly = true,
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            BackColor = RafiqTheme.SurfaceSubtle
        };
        fieldsPanel.Controls.Add(_txtVideoResult);

        _pnlError = new AntdUI.Panel
        {
            Dock = DockStyle.Bottom,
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

        card.Controls.Add(fieldsPanel);
        card.Controls.Add(_pnlError);
        body.Controls.Add(card);

        Controls.Add(body);
        Controls.Add(footer);
        Controls.Add(header);

        AcceptButton = _btnFetch;
        _presenter = new LessonVideoPresenter(this, courseService, authManager);
    }

    public string LessonIdText => _txtLessonId.Text;

    public string VideoResultText
    {
        set => _txtVideoResult.Text = value;
    }

    public bool CanOpenInBrowser
    {
        set => _btnOpenBrowser.Enabled = value;
    }

    public string ErrorMessage
    {
        set
        {
            _lblError.Text = value;
            _pnlError.Visible = !string.IsNullOrWhiteSpace(value);
        }
    }

    public bool IsLoading
    {
        set
        {
            _btnFetch.Enabled = !value;
            _btnFetch.Loading = value;
            _btnFetch.Text = value ? "Loading..." : "Get Video";
            _txtLessonId.Enabled = !value;
            UseWaitCursor = value;
        }
    }

    public void OpenUrlInBrowser(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            ErrorMessage = "Unable to launch the default browser for this URL.";
        }
    }

    public void CloseForm() => Close();
}
