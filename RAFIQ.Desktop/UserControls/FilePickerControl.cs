using RAFIQ.Desktop.Theme;

namespace RAFIQ.Desktop.UserControls;

public class FilePickerControl : UserControl
{
    private readonly AntdUI.Input _txtFilePath;
    private readonly AntdUI.Button _btnBrowse;
    private readonly AntdUI.Button _btnClear;

    public string Filter { get; set; } = "All Files (*.*)|*.*";
    public string DialogTitle { get; set; } = "Select File";
    public string SelectedFilePath
    {
        get => _txtFilePath.Text;
        set => _txtFilePath.Text = value;
    }

    public event EventHandler? FileChanged;

    public FilePickerControl()
    {
        Height = 32;
        BackColor = Color.Transparent;

        _txtFilePath = new AntdUI.Input
        {
            ReadOnly = true,
            Font = RafiqTheme.BodyFont,
            Location = new Point(0, 1),
            Height = 30,
            Radius = RafiqTheme.ControlRadius,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            PlaceholderText = "No file selected..."
        };

        _btnBrowse = new AntdUI.Button
        {
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Radius = RafiqTheme.ControlRadius,
            Size = new Size(80, 30),
            Text = "Browse...",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _btnBrowse.Click += OnBrowseClick;

        _btnClear = new AntdUI.Button
        {
            Font = new Font("Segoe UI", 8.5F),
            Radius = RafiqTheme.ControlRadius,
            Size = new Size(60, 30),
            Text = "Clear",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _btnClear.Click += (_, _) =>
        {
            _txtFilePath.Text = string.Empty;
            FileChanged?.Invoke(this, EventArgs.Empty);
        };

        Controls.Add(_txtFilePath);
        Controls.Add(_btnBrowse);
        Controls.Add(_btnClear);

        Resize += (_, _) => LayoutControls();
        LayoutControls();
    }

    private void LayoutControls()
    {
        _btnClear.Location = new Point(Width - _btnClear.Width, 1);
        _btnBrowse.Location = new Point(_btnClear.Left - _btnBrowse.Width - 6, 1);
        _txtFilePath.Width = Math.Max(80, _btnBrowse.Left - 8);
    }

    private void OnBrowseClick(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = DialogTitle,
            Filter = Filter,
            CheckFileExists = true
        };

        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            _txtFilePath.Text = dialog.FileName;
            FileChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
