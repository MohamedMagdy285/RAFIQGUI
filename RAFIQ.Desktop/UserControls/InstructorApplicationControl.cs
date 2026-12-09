using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.UserControls;

public class InstructorApplicationControl : UserControl, IInstructorApplicationView
{
    private readonly InstructorApplicationPresenter _presenter;

    private readonly AntdUI.Label _lblSection1;
    private readonly AntdUI.Label _lblWorkPrefTitle;
    private readonly AntdUI.Select _cmbWorkPreference;
    private readonly AntdUI.Label _lblWorkPrefHint;
    private readonly AntdUI.Label _lblJobRoleTitle;
    private readonly AntdUI.Input _txtJobRoleId;
    private readonly AntdUI.Label _lblJobRoleHint;

    private readonly AntdUI.Label _lblSection2;
    private readonly AntdUI.Label _lblResumeTitle;
    private readonly FilePickerControl _resumePicker;
    private readonly AntdUI.Label _lblSelectedFile;

    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;
    private readonly AntdUI.Panel _pnlSuccess;
    private readonly AntdUI.Label _lblSuccess;

    private readonly AntdUI.Button _btnSubmit;
    private readonly AntdUI.Button _btnReset;
    private readonly AntdUI.Label _lblLoadingStatus;

    public event EventHandler? SubmitRequested;
    public event EventHandler? CancelRequested;

    public InstructorApplicationControl(
        IInstructorApplicationService applicationService,
        IAuthManager authManager)
    {
        Dock = DockStyle.Fill;
        BackColor = RafiqTheme.Surface;
        AutoScroll = true;
        Padding = new Padding(4);

        _lblSection1 = new AntdUI.Label
        {
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.SectionTitleFont,
            ForeColor = RafiqTheme.Primary,
            Text = "1. Role & Work Preferences"
        };

        _lblWorkPrefTitle = MakeFieldLabel("Work Preference *");
        _cmbWorkPreference = new AntdUI.Select
        {
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        _cmbWorkPreference.Items.AddRange(Enum.GetValues<WorkPreference>().Cast<object>().ToArray());
        _cmbWorkPreference.SelectedIndex = 0;

        _lblWorkPrefHint = new AntdUI.Label
        {
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.CaptionFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Select your preferred teaching mode (Remote, Onsite, or Hybrid)."
        };

        _lblJobRoleTitle = MakeFieldLabel("Job Role ID *");
        _txtJobRoleId = new AntdUI.Input
        {
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "e.g. 1"
        };
        _txtJobRoleId.TextChanged += (_, _) => UpdateJobRoleValidationHint();

        _lblJobRoleHint = new AntdUI.Label
        {
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.CaptionFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Enter a positive numeric Job Role ID (>= 1)."
        };

        _lblSection2 = new AntdUI.Label
        {
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.SectionTitleFont,
            ForeColor = RafiqTheme.Primary,
            Text = "2. Resume Document"
        };

        _lblResumeTitle = MakeFieldLabel("Resume File (PDF, DOC, or DOCX) *");
        _resumePicker = new FilePickerControl
        {
            DialogTitle = "Select Resume",
            Filter = "Documents (*.pdf;*.doc;*.docx)|*.pdf;*.doc;*.docx|All Files (*.*)|*.*"
        };
        _resumePicker.FileChanged += (_, _) => UpdateSelectedFileSummary();

        _lblSelectedFile = new AntdUI.Label
        {
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.CaptionFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "No resume file selected. Use Browse to choose a file or Clear to remove it."
        };

        _pnlError = new AntdUI.Panel
        {
            Back = Color.FromArgb(254, 242, 242),
            BorderColor = Color.FromArgb(254, 202, 202),
            BorderWidth = 1F,
            Radius = RafiqTheme.ControlRadius,
            Padding = new Padding(12, 8, 12, 8),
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

        _pnlSuccess = new AntdUI.Panel
        {
            Back = Color.FromArgb(236, 253, 245),
            BorderColor = Color.FromArgb(167, 243, 208),
            BorderWidth = 1F,
            Radius = RafiqTheme.ControlRadius,
            Padding = new Padding(12, 8, 12, 8),
            Visible = false
        };
        _lblSuccess = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(236, 253, 245),
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = Color.FromArgb(6, 95, 70),
            TextAlign = ContentAlignment.MiddleLeft
        };
        _pnlSuccess.Controls.Add(_lblSuccess);

        _btnSubmit = new AntdUI.Button
        {
            Size = new Size(196, 38),
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Submit Application",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Primary
        };
        _btnSubmit.Click += (_, e) =>
        {
            _pnlSuccess.Visible = false;
            LayoutControls();
            SubmitRequested?.Invoke(this, e);
        };

        _btnReset = new AntdUI.Button
        {
            Size = new Size(100, 38),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Reset",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default
        };
        _btnReset.Click += (_, e) => CancelRequested?.Invoke(this, e);

        _lblLoadingStatus = new AntdUI.Label
        {
            Size = new Size(220, 38),
            BackColor = RafiqTheme.Surface,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.Primary,
            Text = "Submitting your application...",
            TextAlign = ContentAlignment.MiddleLeft,
            Visible = false
        };

        Controls.AddRange(
        [
            _lblSection1, _lblWorkPrefTitle, _cmbWorkPreference, _lblWorkPrefHint,
            _lblJobRoleTitle, _txtJobRoleId, _lblJobRoleHint,
            _lblSection2, _lblResumeTitle, _resumePicker, _lblSelectedFile,
            _pnlError, _pnlSuccess, _btnSubmit, _btnReset, _lblLoadingStatus
        ]);

        SizeChanged += (_, _) => LayoutControls();
        LayoutControls();

        _presenter = new InstructorApplicationPresenter(this, applicationService, authManager);
    }

    public string? ResumeFilePath => _resumePicker.SelectedFilePath;

    public WorkPreference SelectedWorkPreference
    {
        get
        {
            if (_cmbWorkPreference.SelectedValue is WorkPreference wp)
                return wp;
            if (_cmbWorkPreference.SelectedIndex >= 0 &&
                _cmbWorkPreference.SelectedIndex < _cmbWorkPreference.Items.Count &&
                _cmbWorkPreference.Items[_cmbWorkPreference.SelectedIndex] is WorkPreference itemWp)
                return itemWp;
            return WorkPreference.Remote;
        }
    }

    public string JobRoleIdText => _txtJobRoleId.Text;

    public string ErrorMessage
    {
        set
        {
            _lblError.Text = value;
            _pnlError.Visible = !string.IsNullOrWhiteSpace(value);
            LayoutControls();
        }
    }

    public bool IsLoading
    {
        set
        {
            _btnSubmit.Enabled = !value;
            _btnSubmit.Loading = value;
            _btnSubmit.Text = value ? "Submitting..." : "Submit Application";
            _btnReset.Enabled = !value;
            _cmbWorkPreference.Enabled = !value;
            _txtJobRoleId.Enabled = !value;
            _resumePicker.Enabled = !value;
            _lblLoadingStatus.Visible = value;
            UseWaitCursor = value;
        }
    }

    public void ShowSuccessAndClose(string message)
    {
        _pnlError.Visible = false;
        _lblLoadingStatus.Visible = false;
        _lblSuccess.Text = message.Replace("\n\n", "  —  ").Replace("\n", " | ");
        _pnlSuccess.Visible = true;
        ResetFields(clearStatusBanners: false);
        LayoutControls();
    }

    public void CloseForm()
    {
        ResetFields();
        LayoutControls();
    }

    private void LayoutControls()
    {
        AutoScroll = false;
        var availWidth = Math.Min(760, Math.Max(360, ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 12));
        var colGap = 20;
        var colWidth = (availWidth - colGap) / 2;
        var y = 4;

        _lblSection1.Location = new Point(0, y);
        _lblSection1.Size = new Size(availWidth, 24);
        y += 32;

        _lblWorkPrefTitle.Location = new Point(0, y);
        _lblWorkPrefTitle.Size = new Size(colWidth, 20);
        _lblJobRoleTitle.Location = new Point(colWidth + colGap, y);
        _lblJobRoleTitle.Size = new Size(colWidth, 20);
        y += 22;

        _cmbWorkPreference.Location = new Point(0, y);
        _cmbWorkPreference.Size = new Size(colWidth, 34);
        _txtJobRoleId.Location = new Point(colWidth + colGap, y);
        _txtJobRoleId.Size = new Size(colWidth, 34);
        y += 38;

        var workHintH = Math.Max(36, MeasureTextHeight(_lblWorkPrefHint.Text, _lblWorkPrefHint.Font, colWidth));
        var roleHintH = Math.Max(36, MeasureTextHeight(_lblJobRoleHint.Text, _lblJobRoleHint.Font, colWidth));
        var rowHintH = Math.Max(workHintH, roleHintH);
        _lblWorkPrefHint.Location = new Point(0, y);
        _lblWorkPrefHint.Size = new Size(colWidth, rowHintH);
        _lblJobRoleHint.Location = new Point(colWidth + colGap, y);
        _lblJobRoleHint.Size = new Size(colWidth, rowHintH);
        y += rowHintH + 10;

        _lblSection2.Location = new Point(0, y);
        _lblSection2.Size = new Size(availWidth, 24);
        y += 32;

        _lblResumeTitle.Location = new Point(0, y);
        _lblResumeTitle.Size = new Size(availWidth, 20);
        y += 22;

        _resumePicker.Location = new Point(0, y);
        _resumePicker.Width = availWidth;
        y += 38;

        var fileHintH = Math.Max(24, MeasureTextHeight(_lblSelectedFile.Text, _lblSelectedFile.Font, availWidth));
        _lblSelectedFile.Location = new Point(0, y);
        _lblSelectedFile.Size = new Size(availWidth, fileHintH);
        y += fileHintH + 12;

        if (_pnlError.Visible)
        {
            var errHeight = MeasureBannerHeight(_lblError.Text, _lblError.Font, availWidth - 24);
            _pnlError.Location = new Point(0, y);
            _pnlError.Size = new Size(availWidth, errHeight);
            y += errHeight + 12;
        }

        if (_pnlSuccess.Visible)
        {
            var okHeight = MeasureBannerHeight(_lblSuccess.Text, _lblSuccess.Font, availWidth - 24);
            _pnlSuccess.Location = new Point(0, y);
            _pnlSuccess.Size = new Size(availWidth, okHeight);
            y += okHeight + 12;
        }

        _btnSubmit.Location = new Point(0, y);
        _btnReset.Location = new Point(208, y);
        if (availWidth >= 560)
        {
            _lblLoadingStatus.Location = new Point(320, y);
            _lblLoadingStatus.Size = new Size(availWidth - 320, 38);
        }
        else
        {
            _lblLoadingStatus.Location = new Point(0, y + 46);
            _lblLoadingStatus.Size = new Size(availWidth, 28);
        }
        AutoScroll = true;
    }

    private static int MeasureTextHeight(string? text, Font font, int textWidth)
    {
        var measured = TextRenderer.MeasureText(
            string.IsNullOrEmpty(text) ? " " : text,
            font,
            new Size(Math.Max(140, textWidth), 0),
            TextFormatFlags.WordBreak);
        return measured.Height + 6;
    }

    private static int MeasureBannerHeight(string? text, Font font, int textWidth)
    {
        var measured = TextRenderer.MeasureText(
            string.IsNullOrEmpty(text) ? " " : text,
            font,
            new Size(Math.Max(160, textWidth), 0),
            TextFormatFlags.WordBreak);
        return Math.Max(46, measured.Height + 20);
    }

    private void UpdateSelectedFileSummary()
    {
        var path = _resumePicker.SelectedFilePath;
        if (string.IsNullOrWhiteSpace(path))
        {
            _lblSelectedFile.ForeColor = RafiqTheme.TextSecondary;
            _lblSelectedFile.Text = "No resume file selected. Use Browse to choose a file or Clear to remove it.";
        }
        else
        {
            _lblSelectedFile.ForeColor = RafiqTheme.StudentGreen;
            _lblSelectedFile.Text = $"Selected file: {Path.GetFileName(path)}";
        }
    }

    private void UpdateJobRoleValidationHint()
    {
        var text = _txtJobRoleId.Text.Trim();
        if (string.IsNullOrEmpty(text))
        {
            _lblJobRoleHint.ForeColor = RafiqTheme.TextSecondary;
            _lblJobRoleHint.Text = "Enter a positive numeric Job Role ID (>= 1).";
            return;
        }

        if (int.TryParse(text, out var id) && id >= 1)
        {
            _lblJobRoleHint.ForeColor = RafiqTheme.StudentGreen;
            _lblJobRoleHint.Text = $"Valid Job Role ID ({id}).";
        }
        else
        {
            _lblJobRoleHint.ForeColor = RafiqTheme.ErrorRed;
            _lblJobRoleHint.Text = "Job Role ID must be a positive integer (>= 1).";
        }
    }

    private void ResetFields(bool clearStatusBanners = true)
    {
        _cmbWorkPreference.SelectedIndex = 0;
        _txtJobRoleId.Text = string.Empty;
        _resumePicker.SelectedFilePath = string.Empty;
        UpdateSelectedFileSummary();
        UpdateJobRoleValidationHint();

        if (clearStatusBanners)
        {
            _pnlError.Visible = false;
            _pnlSuccess.Visible = false;
        }
    }

    private static AntdUI.Label MakeFieldLabel(string text) => new()
    {
        BackColor = RafiqTheme.Surface,
        Font = RafiqTheme.BodyBoldFont,
        ForeColor = RafiqTheme.TextPrimary,
        Text = text
    };
}
