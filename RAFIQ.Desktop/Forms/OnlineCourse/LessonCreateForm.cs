using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.UserControls;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.OnlineCourse;

public class LessonCreateForm : Form, ILessonCreateView
{
    private readonly LessonCreatePresenter _presenter;

    private readonly AntdUI.Input _txtTitle;
    private readonly AntdUI.Input _txtDescription;
    private readonly AntdUI.Input _txtSectionId;
    private readonly FilePickerControl _videoPicker;
    private readonly Panel _pnlProgress;
    private readonly AntdUI.Progress _progressBar;
    private readonly AntdUI.Label _lblProgressStatus;
    private readonly AntdUI.Label _lblProgressPct;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;
    private readonly AntdUI.Button _btnSubmit;
    private readonly AntdUI.Button _btnCancelUpload;
    private readonly AntdUI.Button _btnCancel;

    public event EventHandler? SubmitRequested;
    public event EventHandler? CancelUploadRequested;
    public event EventHandler? CancelRequested;

    public LessonCreateForm(IOnlineCourseService courseService, IAuthManager authManager)
    {
        ClientSize = new Size(560, 600);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = RafiqTheme.Canvas;
        Text = "Add Video Lesson";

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
            Text = "Add Video Lesson"
        };
        var lblHeaderSub = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Upload a video lesson and attach it to a course section."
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
        _btnCancel = new AntdUI.Button
        {
            Dock = DockStyle.Left,
            Width = 108,
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Cancel",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default
        };
        _btnCancel.Click += (_, e) => CancelRequested?.Invoke(this, e);

        _btnCancelUpload = new AntdUI.Button
        {
            Dock = DockStyle.Left,
            Width = 132,
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Cancel Upload",
            Cursor = Cursors.Hand,
            Visible = false,
            Type = AntdUI.TTypeMini.Error
        };
        _btnCancelUpload.Click += (_, e) =>
        {
            _btnCancelUpload.Enabled = false;
            if (_lblProgressStatus is not null)
            {
                _lblProgressStatus.Text = "Cancelling upload...";
            }
            CancelUploadRequested?.Invoke(this, e);
        };

        _btnSubmit = new AntdUI.Button
        {
            Dock = DockStyle.Right,
            Width = 180,
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Upload Lesson",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Primary
        };
        _btnSubmit.Click += (_, e) => SubmitRequested?.Invoke(this, e);
        footer.Controls.Add(_btnSubmit);
        footer.Controls.Add(_btnCancelUpload);
        footer.Controls.Add(_btnCancel);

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

        var y = 4;
        fieldsPanel.Controls.Add(MakeLabel("Lesson Title *", 0, y));
        _txtTitle = new AntdUI.Input
        {
            Location = new Point(0, y + 22),
            Size = new Size(472, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        fieldsPanel.Controls.Add(_txtTitle);

        y += 62;
        fieldsPanel.Controls.Add(MakeLabel("Description *", 0, y));
        _txtDescription = new AntdUI.Input
        {
            Location = new Point(0, y + 22),
            Size = new Size(472, 76),
            Multiline = true,
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        fieldsPanel.Controls.Add(_txtDescription);

        y += 104;
        fieldsPanel.Controls.Add(MakeLabel("Section ID *", 0, y));
        _txtSectionId = new AntdUI.Input
        {
            Location = new Point(0, y + 22),
            Size = new Size(228, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "1"
        };
        fieldsPanel.Controls.Add(_txtSectionId);

        y += 62;
        fieldsPanel.Controls.Add(MakeLabel("Video File *", 0, y));
        _videoPicker = new FilePickerControl
        {
            Location = new Point(0, y + 22),
            Width = 472,
            DialogTitle = "Select Lesson Video",
            Filter = "Video Files (*.mp4;*.mov;*.avi;*.mkv)|*.mp4;*.mov;*.avi;*.mkv|All Files (*.*)|*.*"
        };
        fieldsPanel.Controls.Add(_videoPicker);

        _pnlProgress = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 52,
            BackColor = RafiqTheme.Surface,
            Padding = new Padding(0, 6, 0, 4),
            Visible = false
        };
        _lblProgressStatus = new AntdUI.Label
        {
            Location = new Point(0, 4),
            Size = new Size(390, 20),
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.CaptionFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Preparing upload..."
        };
        _lblProgressPct = new AntdUI.Label
        {
            Location = new Point(396, 4),
            Size = new Size(76, 20),
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.Primary,
            Text = "0%",
            TextAlign = ContentAlignment.MiddleRight
        };
        _progressBar = new AntdUI.Progress
        {
            Location = new Point(0, 28),
            Size = new Size(472, 14),
            Radius = 6,
            Value = 0F,
            Fill = RafiqTheme.Primary
        };
        _pnlProgress.Controls.Add(_lblProgressStatus);
        _pnlProgress.Controls.Add(_lblProgressPct);
        _pnlProgress.Controls.Add(_progressBar);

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
        card.Controls.Add(_pnlProgress);
        card.Controls.Add(_pnlError);
        body.Controls.Add(card);

        Controls.Add(body);
        Controls.Add(footer);
        Controls.Add(header);

        AcceptButton = _btnSubmit;
        FormClosing += (_, _) =>
        {
            if (_btnCancelUpload.Visible)
                CancelUploadRequested?.Invoke(this, EventArgs.Empty);
        };
        _presenter = new LessonCreatePresenter(this, courseService, authManager);
    }

    public string LessonTitle => _txtTitle.Text;
    public string Description => _txtDescription.Text;
    public string? VideoFilePath => _videoPicker.SelectedFilePath;
    public string SectionIdText => _txtSectionId.Text;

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
            _btnSubmit.Enabled = !value;
            _btnSubmit.Loading = value;
            _btnSubmit.Text = value ? "Uploading..." : "Upload Lesson";
            _btnCancel.Visible = !value;
            _btnCancelUpload.Visible = value;
            _btnCancelUpload.Enabled = value;
            _pnlProgress.Visible = value;
            _txtTitle.Enabled = !value;
            _txtDescription.Enabled = !value;
            _txtSectionId.Enabled = !value;
            _videoPicker.Enabled = !value;
            if (!value)
            {
                _progressBar.Value = 0F;
                _lblProgressPct.Text = "0%";
            }
            UseWaitCursor = value;
        }
    }

    public void UpdateUploadProgress(int percentage, string statusMessage)
    {
        if (IsDisposed || Disposing)
            return;

        var clamped = Math.Clamp(percentage, 0, 100);
        _progressBar.Value = clamped / 100F;
        _lblProgressPct.Text = $"{clamped}%";
        _lblProgressStatus.Text = statusMessage;
    }

    public void ShowSuccessAndClose(string message)
    {
        MessageBox.Show(this, message, "Lesson Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }

    public void CloseForm() => Close();

    protected override bool ProcessDialogKey(Keys keyData)
    {
        if (keyData == Keys.Enter && _txtDescription.Focused)
            return false;
        return base.ProcessDialogKey(keyData);
    }

    private static AntdUI.Label MakeLabel(string text, int x, int y) => new()
    {
        Location = new Point(x, y),
        Size = new Size(200, 20),
        BackColor = RafiqTheme.Surface,
        Font = RafiqTheme.BodyBoldFont,
        ForeColor = RafiqTheme.TextPrimary,
        Text = text
    };
}
