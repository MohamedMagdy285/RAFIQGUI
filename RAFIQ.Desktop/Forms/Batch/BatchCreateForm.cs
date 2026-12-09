using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.UserControls;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.Batch;

public class BatchCreateForm : Form, IBatchCreateView
{
    private readonly BatchCreatePresenter _presenter;

    private readonly AntdUI.Input _txtTitle;
    private readonly AntdUI.Input _txtDescription;
    private readonly AntdUI.Input _txtRound;
    private readonly AntdUI.DatePicker _dtStart;
    private readonly AntdUI.DatePicker _dtEnd;
    private readonly AntdUI.Input _txtLocationName;
    private readonly AntdUI.Input _txtMapsUrl;
    private readonly AntdUI.Input _txtPrice;
    private readonly AntdUI.Select _cmbStatus;
    private readonly AntdUI.Input _txtMaxCapacity;
    private readonly AntdUI.Input _txtCategoryId;
    private readonly AntdUI.Input _txtInstructorId;
    private readonly FilePickerControl _thumbnailPicker;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;
    private readonly AntdUI.Button _btnSubmit;
    private readonly AntdUI.Button _btnCancel;

    public event EventHandler? SubmitRequested;
    public event EventHandler? CancelRequested;

    public BatchCreateForm(IBatchService batchService, IAuthManager authManager)
    {
        ClientSize = new Size(680, 756);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = RafiqTheme.Canvas;
        Text = "Create Batch";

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
            Text = "Create Training Batch"
        };
        var lblHeaderSub = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Configure course details, dates, capacity, and location."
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
            Text = "Create Batch",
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
            BackColor = RafiqTheme.Surface,
            AutoScroll = true
        };

        var y = 4;
        fieldsPanel.Controls.Add(MakeLabel("Course Title *", 0, y));
        _txtTitle = new AntdUI.Input
        {
            Location = new Point(0, y + 22),
            Size = new Size(380, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        fieldsPanel.Controls.Add(_txtTitle);

        fieldsPanel.Controls.Add(MakeLabel("Round *", 396, y));
        _txtRound = new AntdUI.Input
        {
            Location = new Point(396, y + 22),
            Size = new Size(176, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "1"
        };
        fieldsPanel.Controls.Add(_txtRound);

        y += 62;
        fieldsPanel.Controls.Add(MakeLabel("Description *", 0, y));
        _txtDescription = new AntdUI.Input
        {
            Location = new Point(0, y + 22),
            Size = new Size(572, 72),
            Multiline = true,
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        fieldsPanel.Controls.Add(_txtDescription);

        y += 100;
        fieldsPanel.Controls.Add(MakeLabel("Start Date *", 0, y));
        _dtStart = new AntdUI.DatePicker
        {
            Location = new Point(0, y + 22),
            Size = new Size(278, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Format = "yyyy-MM-dd",
            Value = DateTime.Now
        };
        fieldsPanel.Controls.Add(_dtStart);

        fieldsPanel.Controls.Add(MakeLabel("End Date *", 294, y));
        _dtEnd = new AntdUI.DatePicker
        {
            Location = new Point(294, y + 22),
            Size = new Size(278, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Format = "yyyy-MM-dd",
            Value = DateTime.Now
        };
        fieldsPanel.Controls.Add(_dtEnd);

        y += 62;
        fieldsPanel.Controls.Add(MakeLabel("Location Name *", 0, y));
        _txtLocationName = new AntdUI.Input
        {
            Location = new Point(0, y + 22),
            Size = new Size(278, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        fieldsPanel.Controls.Add(_txtLocationName);

        fieldsPanel.Controls.Add(MakeLabel("Google Maps URL *", 294, y));
        _txtMapsUrl = new AntdUI.Input
        {
            Location = new Point(294, y + 22),
            Size = new Size(278, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "https://maps.google.com/..."
        };
        fieldsPanel.Controls.Add(_txtMapsUrl);

        y += 62;
        fieldsPanel.Controls.Add(MakeLabel("Price (EGP) *", 0, y));
        _txtPrice = new AntdUI.Input
        {
            Location = new Point(0, y + 22),
            Size = new Size(180, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "0.00"
        };
        fieldsPanel.Controls.Add(_txtPrice);

        fieldsPanel.Controls.Add(MakeLabel("Batch Status *", 196, y));
        _cmbStatus = new AntdUI.Select
        {
            Location = new Point(196, y + 22),
            Size = new Size(180, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        _cmbStatus.Items.AddRange(Enum.GetValues<BatchStatus>().Cast<object>().ToArray());
        _cmbStatus.SelectedIndex = 0;
        fieldsPanel.Controls.Add(_cmbStatus);

        fieldsPanel.Controls.Add(MakeLabel("Max Capacity *", 392, y));
        _txtMaxCapacity = new AntdUI.Input
        {
            Location = new Point(392, y + 22),
            Size = new Size(180, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "25"
        };
        fieldsPanel.Controls.Add(_txtMaxCapacity);

        y += 62;
        fieldsPanel.Controls.Add(MakeLabel("Course Category ID *", 0, y));
        _txtCategoryId = new AntdUI.Input
        {
            Location = new Point(0, y + 22),
            Size = new Size(278, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "1"
        };
        fieldsPanel.Controls.Add(_txtCategoryId);

        fieldsPanel.Controls.Add(MakeLabel("Instructor ID *", 294, y));
        _txtInstructorId = new AntdUI.Input
        {
            Location = new Point(294, y + 22),
            Size = new Size(278, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        fieldsPanel.Controls.Add(_txtInstructorId);

        y += 62;
        fieldsPanel.Controls.Add(MakeLabel("Thumbnail Snapshot (optional)", 0, y, 260));
        _thumbnailPicker = new FilePickerControl
        {
            Location = new Point(0, y + 22),
            Width = 572,
            DialogTitle = "Select Batch Thumbnail",
            Filter = "Image Files (*.png;*.jpg;*.jpeg;*.webp)|*.png;*.jpg;*.jpeg;*.webp|All Files (*.*)|*.*"
        };
        fieldsPanel.Controls.Add(_thumbnailPicker);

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
        _presenter = new BatchCreatePresenter(this, batchService, authManager);
    }

    public string CourseTitle => _txtTitle.Text;
    public string Description => _txtDescription.Text;
    public string RoundText => _txtRound.Text;
    public DateTime StartDate => _dtStart.Value ?? DateTime.Now;
    public DateTime EndDate => _dtEnd.Value ?? DateTime.Now;
    public string LocationName => _txtLocationName.Text;
    public string GoogleMapsUrl => _txtMapsUrl.Text;
    public string PriceText => _txtPrice.Text;
    public BatchStatus SelectedStatus
    {
        get
        {
            if (_cmbStatus.SelectedValue is BatchStatus status)
                return status;
            if (_cmbStatus.SelectedIndex >= 0 &&
                _cmbStatus.SelectedIndex < _cmbStatus.Items.Count &&
                _cmbStatus.Items[_cmbStatus.SelectedIndex] is BatchStatus itemStatus)
                return itemStatus;
            return BatchStatus.Available;
        }
    }
    public string MaxCapacityText => _txtMaxCapacity.Text;
    public string CourseCategoryIdText => _txtCategoryId.Text;
    public string InstructorId => _txtInstructorId.Text;
    public string? ThumbnailFilePath => _thumbnailPicker.SelectedFilePath;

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
            _btnSubmit.Text = value ? "Creating..." : "Create Batch";
            _btnCancel.Enabled = !value;
            UseWaitCursor = value;
        }
    }

    public void ShowSuccessAndClose(string message)
    {
        MessageBox.Show(this, message, "Batch Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    private static AntdUI.Label MakeLabel(string text, int x, int y, int width = 180) => new()
    {
        Location = new Point(x, y),
        Size = new Size(width, 20),
        BackColor = RafiqTheme.Surface,
        Font = RafiqTheme.BodyBoldFont,
        ForeColor = RafiqTheme.TextPrimary,
        Text = text
    };
}
