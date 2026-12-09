using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.Batch;

public class BatchScheduleCreateForm : Form, IBatchScheduleCreateView
{
    private readonly BatchScheduleCreatePresenter _presenter;

    private readonly AntdUI.Input _txtBatchId;
    private readonly AntdUI.Select _cmbDay;
    private readonly AntdUI.TimePicker _dtStartTime;
    private readonly AntdUI.TimePicker _dtEndTime;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;
    private readonly AntdUI.Button _btnSubmit;
    private readonly AntdUI.Button _btnCancel;

    public event EventHandler? SubmitRequested;
    public event EventHandler? CancelRequested;

    public BatchScheduleCreateForm(IBatchService batchService, IAuthManager authManager)
    {
        ClientSize = new Size(500, 390);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = RafiqTheme.Canvas;
        Text = "Add Batch Schedule";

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
            Text = "Add Batch Schedule"
        };
        var lblHeaderSub = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Assign a weekly day and session time window."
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
            Width = 180,
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Add Schedule",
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

        fieldsPanel.Controls.Add(MakeLabel("Batch ID *", 0, 4));
        _txtBatchId = new AntdUI.Input
        {
            Location = new Point(0, 26),
            Size = new Size(198, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "1"
        };
        fieldsPanel.Controls.Add(_txtBatchId);

        fieldsPanel.Controls.Add(MakeLabel("Day of Week *", 214, 4));
        _cmbDay = new AntdUI.Select
        {
            Location = new Point(214, 26),
            Size = new Size(198, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        _cmbDay.Items.AddRange(Enum.GetValues<DaysOfWeek>().Cast<object>().ToArray());
        _cmbDay.SelectedIndex = 0;
        fieldsPanel.Controls.Add(_cmbDay);

        fieldsPanel.Controls.Add(MakeLabel("Start Time *", 0, 74));
        _dtStartTime = new AntdUI.TimePicker
        {
            Location = new Point(0, 96),
            Size = new Size(198, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Format = "HH:mm",
            Value = TimeSpan.FromHours(18)
        };
        fieldsPanel.Controls.Add(_dtStartTime);

        fieldsPanel.Controls.Add(MakeLabel("End Time *", 214, 74));
        _dtEndTime = new AntdUI.TimePicker
        {
            Location = new Point(214, 96),
            Size = new Size(198, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Format = "HH:mm",
            Value = TimeSpan.FromHours(21)
        };
        fieldsPanel.Controls.Add(_dtEndTime);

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
        _presenter = new BatchScheduleCreatePresenter(this, batchService, authManager);
    }

    public DaysOfWeek SelectedDay
    {
        get
        {
            if (_cmbDay.SelectedValue is DaysOfWeek day)
                return day;
            if (_cmbDay.SelectedIndex >= 0 &&
                _cmbDay.SelectedIndex < _cmbDay.Items.Count &&
                _cmbDay.Items[_cmbDay.SelectedIndex] is DaysOfWeek itemDay)
                return itemDay;
            return DaysOfWeek.Monday;
        }
    }
    public TimeSpan StartTime => _dtStartTime.Value ?? TimeSpan.Zero;
    public TimeSpan EndTime => _dtEndTime.Value ?? TimeSpan.Zero;
    public string BatchIdText => _txtBatchId.Text;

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
            _btnSubmit.Text = value ? "Adding..." : "Add Schedule";
            _btnCancel.Enabled = !value;
            UseWaitCursor = value;
        }
    }

    public void ShowSuccessAndClose(string message)
    {
        MessageBox.Show(this, message, "Schedule Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }

    public void CloseForm() => Close();

    private static AntdUI.Label MakeLabel(string text, int x, int y) => new()
    {
        Location = new Point(x, y),
        Size = new Size(198, 20),
        BackColor = RafiqTheme.Surface,
        Font = RafiqTheme.BodyBoldFont,
        ForeColor = RafiqTheme.TextPrimary,
        Text = text
    };
}
