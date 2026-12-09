using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.UserControls;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.Instructor;

public class InstructorApplicationForm : Form, IInstructorApplicationView
{
    private readonly InstructorApplicationPresenter _presenter;

    private readonly AntdUI.Select _cmbWorkPreference;
    private readonly AntdUI.Input _txtJobRoleId;
    private readonly FilePickerControl _resumePicker;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;
    private readonly AntdUI.Button _btnSubmit;
    private readonly AntdUI.Button _btnCancel;

    public event EventHandler? SubmitRequested;
    public event EventHandler? CancelRequested;

    public InstructorApplicationForm(
        IInstructorApplicationService applicationService,
        IAuthManager authManager)
    {
        ClientSize = new Size(540, 390);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = RafiqTheme.Canvas;
        Text = "Apply as Instructor";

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
            Text = "Apply as Instructor"
        };
        var lblHeaderSub = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Choose your work preference, role ID, and upload your resume."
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

        _btnSubmit = new AntdUI.Button
        {
            Dock = DockStyle.Right,
            Width = 186,
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Submit Application",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Primary
        };
        _btnSubmit.Click += (_, e) => SubmitRequested?.Invoke(this, e);
        footer.Controls.Add(_btnSubmit);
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

        fieldsPanel.Controls.Add(MakeLabel("Work Preference *", 0, 4, 216));
        _cmbWorkPreference = new AntdUI.Select
        {
            Location = new Point(0, 26),
            Size = new Size(216, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        _cmbWorkPreference.Items.AddRange(Enum.GetValues<WorkPreference>().Cast<object>().ToArray());
        _cmbWorkPreference.SelectedIndex = 0;
        fieldsPanel.Controls.Add(_cmbWorkPreference);

        fieldsPanel.Controls.Add(MakeLabel("Job Role ID *", 236, 4, 216));
        _txtJobRoleId = new AntdUI.Input
        {
            Location = new Point(236, 26),
            Size = new Size(216, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "1"
        };
        fieldsPanel.Controls.Add(_txtJobRoleId);

        fieldsPanel.Controls.Add(MakeLabel("Resume (PDF / Word) *", 0, 72, 260));
        _resumePicker = new FilePickerControl
        {
            Location = new Point(0, 94),
            Width = 452,
            DialogTitle = "Select Resume",
            Filter = "Documents (*.pdf;*.doc;*.docx)|*.pdf;*.doc;*.docx|All Files (*.*)|*.*"
        };
        fieldsPanel.Controls.Add(_resumePicker);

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

        AcceptButton = _btnSubmit;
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
        }
    }

    public bool IsLoading
    {
        set
        {
            _btnSubmit.Enabled = !value;
            _btnSubmit.Loading = value;
            _btnSubmit.Text = value ? "Submitting..." : "Submit Application";
            _btnCancel.Enabled = !value;
            UseWaitCursor = value;
        }
    }

    public void ShowSuccessAndClose(string message)
    {
        MessageBox.Show(this, message, "Application Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }

    public void CloseForm() => Close();

    private static AntdUI.Label MakeLabel(string text, int x, int y, int width) => new()
    {
        Location = new Point(x, y),
        Size = new Size(width, 20),
        BackColor = RafiqTheme.Surface,
        Font = RafiqTheme.BodyBoldFont,
        ForeColor = RafiqTheme.TextPrimary,
        Text = text
    };
}
