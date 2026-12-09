using System.Diagnostics;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.Instructor;

public class ApplicationDetailsForm : Form, IApplicationDetailsView
{
    private readonly ApplicationDetailsPresenter _presenter;
    private readonly List<string> _tempFiles = new();

    private readonly AntdUI.Label _lblHeader;
    private readonly AntdUI.Tag _tagStatus;
    private readonly Panel _infoScroll;
    private readonly AntdUI.Label _lblInstructorId;
    private readonly AntdUI.Label _lblJobRole;
    private readonly AntdUI.Label _lblPreference;
    private readonly AntdUI.Label _lblCreatedAt;
    private readonly AntdUI.Label _lblResumeUrl;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;
    private readonly AntdUI.Panel _pnlLoading;
    private readonly AntdUI.Label _lblLoading;
    private readonly AntdUI.Button _btnSaveResume;
    private readonly AntdUI.Button _btnOpenResume;
    private readonly AntdUI.Button _btnApprove;
    private readonly AntdUI.Button _btnReject;
    private readonly AntdUI.Button _btnClose;

    private bool _isActionable;
    private bool _hasDisplayedData;

    public bool HasChanges { get; private set; }

    public event EventHandler? LoadRequested;
    public event EventHandler? SaveResumeRequested;
    public event EventHandler? OpenResumeRequested;
    public event EventHandler? ApproveRequested;
    public event EventHandler? RejectRequested;
    public event EventHandler? CloseRequested;

    public ApplicationDetailsForm(
        IInstructorApplicationService applicationService,
        IAuthManager authManager,
        int applicationId)
    {
        ClientSize = new Size(680, 490);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = RafiqTheme.Canvas;
        Text = $"Application Details — #{applicationId}";

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(24, 14, 24, 8)
        };
        _lblHeader = new AntdUI.Label
        {
            Dock = DockStyle.Left,
            Width = 460,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.PageTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = $"Application #{applicationId}",
            TextAlign = ContentAlignment.MiddleLeft
        };
        _tagStatus = new AntdUI.Tag
        {
            Dock = DockStyle.Right,
            Width = 120,
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "-",
            Type = AntdUI.TTypeMini.Default
        };
        header.Controls.Add(_lblHeader);
        header.Controls.Add(_tagStatus);

        var bottomBar = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(24, 8, 24, 14)
        };

        _btnClose = new AntdUI.Button
        {
            Dock = DockStyle.Left,
            Width = 104,
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Close",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default
        };
        _btnClose.Click += (_, e) => CloseRequested?.Invoke(this, e);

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

        _btnApprove = new AntdUI.Button
        {
            Size = new Size(124, 38),
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Approve",
            Cursor = Cursors.Hand,
            Enabled = false,
            Margin = Padding.Empty,
            Type = AntdUI.TTypeMini.Success
        };
        _btnApprove.Click += (_, e) => ApproveRequested?.Invoke(this, e);

        _btnReject = new AntdUI.Button
        {
            Size = new Size(124, 38),
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Reject",
            Cursor = Cursors.Hand,
            Enabled = false,
            Margin = new Padding(0, 0, 10, 0),
            Type = AntdUI.TTypeMini.Error
        };
        _btnReject.Click += (_, e) => RejectRequested?.Invoke(this, e);

        rightActions.Controls.Add(_btnApprove);
        rightActions.Controls.Add(_btnReject);

        bottomBar.Controls.Add(rightActions);
        bottomBar.Controls.Add(_btnClose);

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
            Text = "Loading application details...",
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

        _lblInstructorId = MakeInfoLabel();
        _lblJobRole = MakeInfoLabel();
        _lblPreference = MakeInfoLabel();
        _lblCreatedAt = MakeInfoLabel();
        _lblResumeUrl = MakeInfoLabel();

        _btnSaveResume = new AntdUI.Button
        {
            Size = new Size(168, 36),
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Save Resume As...",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default
        };
        _btnSaveResume.Click += (_, e) => SaveResumeRequested?.Invoke(this, e);

        _btnOpenResume = new AntdUI.Button
        {
            Size = new Size(168, 36),
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Open Resume (PDF)",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Primary
        };
        _btnOpenResume.Click += (_, e) => OpenResumeRequested?.Invoke(this, e);

        _infoScroll.Controls.AddRange(
        [
            _lblInstructorId, _lblJobRole, _lblPreference,
            _lblCreatedAt, _lblResumeUrl, _btnSaveResume, _btnOpenResume
        ]);
        detailsCard.Controls.Add(_infoScroll);

        body.Controls.Add(detailsCard);
        body.Controls.Add(_pnlLoading);
        body.Controls.Add(_pnlError);

        Controls.Add(body);
        Controls.Add(bottomBar);
        Controls.Add(header);

        _presenter = new ApplicationDetailsPresenter(this, applicationService, authManager, applicationId);
        Load += (_, e) => LoadRequested?.Invoke(this, e);
    }

    public bool IsActionable
    {
        set
        {
            if (IsDisposed || Disposing) return;
            _isActionable = value;
            _btnApprove.Enabled = value;
            _btnReject.Enabled = value;
        }
    }

    public bool IsLoading
    {
        set
        {
            if (IsDisposed || Disposing || _btnSaveResume.IsDisposed || _btnApprove.IsDisposed)
                return;
            _lblLoading.Text = _hasDisplayedData
                ? "Processing request..."
                : "Loading application details...";
            _pnlLoading.Visible = value;
            _btnSaveResume.Enabled = !value;
            _btnOpenResume.Enabled = !value;
            _btnApprove.Enabled = !value && _isActionable;
            _btnReject.Enabled = !value && _isActionable;
            UseWaitCursor = value;
        }
    }

    public string ErrorMessage
    {
        set
        {
            if (IsDisposed || Disposing) return;
            _lblError.Text = value;
            _pnlError.Visible = !string.IsNullOrWhiteSpace(value);
        }
    }

    public void DisplayApplication(ApplicationResponse application)
    {
        if (IsDisposed || Disposing) return;
        _hasDisplayedData = true;
        _lblHeader.Text = $"Application #{application.Id}";
        _tagStatus.Text = application.ApplicationStauts.ToString();
        _tagStatus.Type = application.ApplicationStauts switch
        {
            ApplicationStauts.Approved => AntdUI.TTypeMini.Success,
            ApplicationStauts.Rejected => AntdUI.TTypeMini.Error,
            _ => AntdUI.TTypeMini.Warn
        };

        _lblInstructorId.Text = $"Applicant / User ID:  {application.InstructorId ?? "-"}";
        _lblJobRole.Text = $"Job Role:  {application.JobRole ?? "-"}";
        _lblPreference.Text = $"Work Preference:  {application.WorkPreference}";
        _lblCreatedAt.Text = $"Submitted At:  {application.CreatedAt:yyyy-MM-dd HH:mm}";
        _lblResumeUrl.Text = $"Resume Reference:  {application.ResumeURL ?? "-"}";

        LayoutInfoFields();
    }

    public bool ConfirmAction(string prompt)
    {
        return MessageBox.Show(
            this,
            prompt,
            "Confirm Decision",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public void SaveResumeFile(ResumeFileResult resume)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Save Applicant Resume",
            Filter = "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*",
            FileName = string.IsNullOrWhiteSpace(resume.FileName) ? "resume.pdf" : resume.FileName
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                File.WriteAllBytes(dialog.FileName, resume.Content);
                ShowInfoMessage($"Resume saved to:\n{dialog.FileName}");
            }
            catch (UnauthorizedAccessException ex)
            {
                ErrorMessage = $"Access denied while saving resume: {ex.Message}";
            }
            catch (IOException ex)
            {
                ErrorMessage = $"Unable to save resume file: {ex.Message}";
            }
        }
    }

    public void OpenResumeInDefaultViewer(ResumeFileResult resume)
    {
        var ext = Path.GetExtension(resume.FileName);
        if (string.IsNullOrWhiteSpace(ext))
            ext = ".pdf";

        var tempPath = Path.Combine(
            Path.GetTempPath(),
            $"RAFIQ_Resume_{Guid.NewGuid():N}{ext}");

        File.WriteAllBytes(tempPath, resume.Content);
        _tempFiles.Add(tempPath);

        try
        {
            Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
        }
        catch
        {
            ErrorMessage = "Unable to open the default PDF viewer for this resume.";
        }
    }

    public void ShowInfoMessage(string message)
    {
        MessageBox.Show(this, message, "RAFIQ", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public void MarkChanged() => HasChanges = true;

    public void CloseDetails() => Close();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var tempPath in _tempFiles)
            {
                try
                {
                    if (File.Exists(tempPath))
                        File.Delete(tempPath);
                }
                catch
                {
                    // External PDF viewer may still hold a file lock; ignore safely.
                }
            }
            _tempFiles.Clear();
        }

        base.Dispose(disposing);
    }

    private void LayoutInfoFields()
    {
        _infoScroll.AutoScroll = false;
        var width = Math.Max(260, _infoScroll.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8);
        var y = 0;

        PlaceRow(_lblInstructorId, width, 24, ref y);
        PlaceRow(_lblJobRole, width, 24, ref y);
        PlaceRow(_lblPreference, width, 24, ref y);
        PlaceRow(_lblCreatedAt, width, 24, ref y);

        var resumeText = string.IsNullOrEmpty(_lblResumeUrl.Text) ? " " : _lblResumeUrl.Text;
        var resumeMeasured = TextRenderer.MeasureText(
            resumeText,
            _lblResumeUrl.Font,
            new Size(width, 0),
            TextFormatFlags.WordBreak);
        _lblResumeUrl.Location = new Point(0, y);
        _lblResumeUrl.Size = new Size(width, Math.Max(24, resumeMeasured.Height + 6));
        y += _lblResumeUrl.Height + 18;

        _btnSaveResume.Location = new Point(0, y);
        _btnOpenResume.Location = new Point(180, y);
        _infoScroll.AutoScroll = true;
    }

    private static void PlaceRow(Control control, int width, int height, ref int y)
    {
        control.Location = new Point(0, y);
        control.Size = new Size(width, height);
        y += height + 8;
    }

    private static AntdUI.Label MakeInfoLabel() => new()
    {
        BackColor = RafiqTheme.Surface,
        Font = RafiqTheme.BodyFont,
        ForeColor = RafiqTheme.TextPrimary
    };
}
