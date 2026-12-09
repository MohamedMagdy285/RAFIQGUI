using Microsoft.Extensions.DependencyInjection;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Forms.Batch;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.UserControls;

public class BatchListControl : UserControl, IBatchListView
{
    private static readonly HttpClient FallbackHttpClient = new() { Timeout = TimeSpan.FromSeconds(6) };

    private readonly IServiceProvider _serviceProvider;
    private readonly BatchListPresenter _presenter;

    private readonly AntdUI.Input _txtSearch;
    private readonly AntdUI.Button _btnRefresh;
    private readonly AntdUI.Button _btnViewDetails;
    private readonly FlowLayoutPanel _flowCards;
    private readonly AntdUI.Label _lblStatus;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;

    private readonly Dictionary<int, AntdUI.Panel> _cardPanels = new();
    private readonly List<PictureBox> _cardThumbnails = new();
    private IReadOnlyList<BatchResponse> _allBatches = Array.Empty<BatchResponse>();
    private int? _selectedBatchId;
    private CancellationTokenSource? _thumbCts;

    public event EventHandler? LoadRequested;
    public event EventHandler<int>? BatchSelected;

    public BatchListControl(IBatchService batchService, IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        Dock = DockStyle.Fill;
        BackColor = RafiqTheme.Surface;

        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = RafiqTheme.Surface,
            Padding = new Padding(0, 2, 0, 10)
        };

        _txtSearch = new AntdUI.Input
        {
            Font = RafiqTheme.BodyFont,
            Location = new Point(0, 2),
            Size = new Size(260, 34),
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "Filter by title or location..."
        };
        _txtSearch.TextChanged += (_, _) => ApplyFilter();

        _btnRefresh = new AntdUI.Button
        {
            Font = RafiqTheme.BodyBoldFont,
            Location = new Point(270, 2),
            Size = new Size(96, 34),
            Radius = RafiqTheme.ControlRadius,
            Text = "Refresh",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default
        };
        _btnRefresh.Click += (_, e) => LoadRequested?.Invoke(this, e);

        _btnViewDetails = new AntdUI.Button
        {
            Font = RafiqTheme.BodyBoldFont,
            Location = new Point(376, 2),
            Size = new Size(118, 34),
            Radius = RafiqTheme.ControlRadius,
            Text = "View Details",
            Cursor = Cursors.Hand,
            Enabled = false,
            Type = AntdUI.TTypeMini.Primary
        };
        _btnViewDetails.Click += (_, _) => OpenSelectedBatch();

        topBar.Controls.Add(_txtSearch);
        topBar.Controls.Add(_btnRefresh);
        topBar.Controls.Add(_btnViewDetails);

        _pnlError = new AntdUI.Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            Back = Color.FromArgb(254, 242, 242),
            BorderColor = Color.FromArgb(254, 202, 202),
            BorderWidth = 1F,
            Radius = RafiqTheme.ControlRadius,
            Padding = new Padding(12, 6, 12, 6),
            Margin = new Padding(0, 0, 0, 8),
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

        var gridCard = RafiqTheme.CreateCardPanel(RafiqTheme.Canvas, RafiqTheme.CardRadius);
        gridCard.Dock = DockStyle.Fill;
        gridCard.Padding = new Padding(4);

        _lblStatus = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        _flowCards = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(12, 12, 4, 12)
        };

        gridCard.Controls.Add(_flowCards);
        gridCard.Controls.Add(_lblStatus);

        Controls.Add(gridCard);
        Controls.Add(_pnlError);
        Controls.Add(topBar);

        _presenter = new BatchListPresenter(this, batchService);
        BatchSelected += (_, batchId) => ShowBatchDetails(batchId);
        Load += (_, e) => LoadRequested?.Invoke(this, e);
    }

    public void SetBatches(IReadOnlyList<BatchResponse> batches)
    {
        _allBatches = batches ?? Array.Empty<BatchResponse>();
        ApplyFilter();
    }

    public string ErrorMessage
    {
        set
        {
            var hasError = !string.IsNullOrWhiteSpace(value);
            _lblError.Text = value;
            _pnlError.Visible = hasError;
            if (hasError)
            {
                _lblStatus.Visible = false;
                _flowCards.Visible = false;
            }
        }
    }

    public string EmptyMessage
    {
        set
        {
            _lblStatus.Text = value;
            var hasEmpty = !string.IsNullOrWhiteSpace(value);
            _lblStatus.Visible = hasEmpty;
            _flowCards.Visible = !hasEmpty;
        }
    }

    public bool IsLoading
    {
        set
        {
            _btnRefresh.Enabled = !value;
            _btnRefresh.Loading = value;
            _txtSearch.Enabled = !value;
            if (value)
            {
                _lblStatus.Text = "Loading batches...";
                _lblStatus.Visible = true;
                _flowCards.Visible = false;
                _btnViewDetails.Enabled = false;
            }
            UseWaitCursor = value;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ClearCards();
        }
        base.Dispose(disposing);
    }

    private void ApplyFilter()
    {
        var query = _txtSearch.Text.Trim();
        var filtered = string.IsNullOrEmpty(query)
            ? _allBatches
            : _allBatches.Where(b =>
                (!string.IsNullOrEmpty(b.CourseTitle) && b.CourseTitle.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(b.LocationName) && b.LocationName.Contains(query, StringComparison.OrdinalIgnoreCase)))
              .ToList();

        ClearCards();
        var ct = (_thumbCts = new CancellationTokenSource()).Token;

        _flowCards.SuspendLayout();
        foreach (var batch in filtered)
        {
            var card = BuildBatchCard(batch, ct);
            _cardPanels[batch.Id] = card;
            _flowCards.Controls.Add(card);
        }
        _flowCards.ResumeLayout(true);

        if (_selectedBatchId.HasValue && _cardPanels.ContainsKey(_selectedBatchId.Value))
            SelectCard(_selectedBatchId.Value);
        else
            _selectedBatchId = null;

        if (filtered.Count == 0 && _allBatches.Count > 0)
        {
            _lblStatus.Text = "No batches match your search.";
            _lblStatus.Visible = true;
            _flowCards.Visible = false;
        }
        else if (filtered.Count > 0)
        {
            _lblStatus.Visible = false;
            _flowCards.Visible = true;
        }

        _btnViewDetails.Enabled = GetSelectedBatchId().HasValue;
    }

    private AntdUI.Panel BuildBatchCard(BatchResponse batch, CancellationToken ct)
    {
        var card = new AntdUI.Panel
        {
            Size = new Size(268, 332),
            Back = RafiqTheme.Surface,
            BorderColor = RafiqTheme.Border,
            BorderWidth = 1F,
            Radius = RafiqTheme.CardRadius,
            Shadow = 2,
            Margin = new Padding(0, 0, 14, 14),
            Padding = new Padding(1),
            Cursor = Cursors.Hand,
            Tag = batch.Id
        };

        var pb = new PictureBox
        {
            Dock = DockStyle.Top,
            Height = 136,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = RafiqTheme.SurfaceSubtle,
            Cursor = Cursors.Hand
        };
        pb.Paint += (_, e) =>
        {
            if (pb.Image is null)
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    "No Thumbnail",
                    RafiqTheme.CaptionFont,
                    pb.ClientRectangle,
                    RafiqTheme.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        };
        _cardThumbnails.Add(pb);

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(12, 10, 12, 10),
            Cursor = Cursors.Hand
        };

        var tagStatus = new AntdUI.Tag
        {
            Location = new Point(12, 10),
            Size = new Size(96, 24),
            Font = RafiqTheme.CaptionFont,
            Radius = RafiqTheme.ControlRadius,
            Text = batch.BatchStatus.ToString(),
            Type = MapBatchStatus(batch.BatchStatus),
            Cursor = Cursors.Hand
        };

        var lblRound = new AntdUI.Label
        {
            Location = new Point(114, 10),
            Size = new Size(140, 24),
            BackColor = Color.Transparent,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.Primary,
            Text = $"Round {batch.Round}",
            TextAlign = ContentAlignment.MiddleRight,
            Cursor = Cursors.Hand
        };

        var lblTitle = new AntdUI.Label
        {
            Location = new Point(12, 42),
            Size = new Size(242, 40),
            BackColor = Color.Transparent,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = string.IsNullOrWhiteSpace(batch.CourseTitle) ? $"Batch #{batch.Id}" : batch.CourseTitle,
            AutoEllipsis = true,
            Cursor = Cursors.Hand
        };

        var lblLocation = new AntdUI.Label
        {
            Location = new Point(12, 86),
            Size = new Size(242, 20),
            BackColor = Color.Transparent,
            Font = RafiqTheme.CaptionFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = $"Location: {(string.IsNullOrWhiteSpace(batch.LocationName) ? "-" : batch.LocationName)}",
            AutoEllipsis = true,
            Cursor = Cursors.Hand
        };

        var lblDates = new AntdUI.Label
        {
            Location = new Point(12, 110),
            Size = new Size(242, 20),
            BackColor = Color.Transparent,
            Font = RafiqTheme.CaptionFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = $"{batch.StartDate:yyyy-MM-dd} → {batch.EndDate:yyyy-MM-dd}",
            AutoEllipsis = true,
            Cursor = Cursors.Hand
        };

        var lblPriceCap = new AntdUI.Label
        {
            Location = new Point(12, 138),
            Size = new Size(242, 24),
            BackColor = Color.Transparent,
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = $"{batch.Price:N2} EGP   •   {batch.Capacity}/{batch.MaxCapacity} seats",
            AutoEllipsis = true,
            Cursor = Cursors.Hand
        };

        var lblId = new AntdUI.Label
        {
            Location = new Point(12, 166),
            Size = new Size(242, 18),
            BackColor = Color.Transparent,
            Font = RafiqTheme.CaptionFont,
            ForeColor = RafiqTheme.TextMuted,
            Text = $"Batch ID #{batch.Id}",
            Cursor = Cursors.Hand
        };

        content.Controls.AddRange([tagStatus, lblRound, lblTitle, lblLocation, lblDates, lblPriceCap, lblId]);
        card.Controls.Add(content);
        card.Controls.Add(pb);

        WireCardInteraction(card, batch.Id);
        _ = LoadThumbnailAsync(pb, batch.Thumbnail, ct);
        return card;
    }

    private void WireCardInteraction(Control root, int batchId)
    {
        root.Click += (_, _) => SelectCard(batchId);
        root.DoubleClick += (_, _) =>
        {
            SelectCard(batchId);
            OpenSelectedBatch();
        };

        foreach (Control child in root.Controls)
        {
            WireCardInteraction(child, batchId);
        }
    }

    private void SelectCard(int batchId)
    {
        _selectedBatchId = batchId;
        foreach (var (id, panel) in _cardPanels)
        {
            var isSelected = id == batchId;
            panel.BorderColor = isSelected ? RafiqTheme.Primary : RafiqTheme.Border;
            panel.BorderWidth = isSelected ? 2F : 1F;
            panel.Back = isSelected ? RafiqTheme.PrimarySoft : RafiqTheme.Surface;
        }
        _btnViewDetails.Enabled = true;
    }

    private void ClearCards()
    {
        if (_thumbCts is not null)
        {
            _thumbCts.Cancel();
            _thumbCts.Dispose();
            _thumbCts = null;
        }

        foreach (var pb in _cardThumbnails)
        {
            if (pb.Image is not null)
            {
                var img = pb.Image;
                pb.Image = null;
                img.Dispose();
            }
        }
        _cardThumbnails.Clear();
        _cardPanels.Clear();

        _flowCards.SuspendLayout();
        while (_flowCards.Controls.Count > 0)
        {
            var ctrl = _flowCards.Controls[0];
            _flowCards.Controls.RemoveAt(0);
            ctrl.Dispose();
        }
        _flowCards.ResumeLayout(true);
    }

    private async Task LoadThumbnailAsync(PictureBox pb, string? thumbnail, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(thumbnail))
            return;

        Bitmap? bmp = null;
        try
        {
            var trimmed = thumbnail.Trim();
            if (File.Exists(trimmed))
            {
                var bytes = await File.ReadAllBytesAsync(trimmed, ct);
                bmp = CreateClonedBitmap(bytes);
            }
            else if (Uri.TryCreate(trimmed, UriKind.Absolute, out var absUri) &&
                     (absUri.Scheme == Uri.UriSchemeHttp || absUri.Scheme == Uri.UriSchemeHttps))
            {
                var client = _serviceProvider.GetService<IHttpClientFactory>()?.CreateClient("RafiqApi")
                    ?? FallbackHttpClient;
                using var response = await client.GetAsync(absUri, ct);
                if (response.IsSuccessStatusCode)
                {
                    var bytes = await response.Content.ReadAsByteArrayAsync(ct);
                    bmp = CreateClonedBitmap(bytes);
                }
            }
            else if (trimmed.StartsWith('/'))
            {
                var client = _serviceProvider.GetService<IHttpClientFactory>()?.CreateClient("RafiqApi");
                if (client?.BaseAddress is not null)
                {
                    using var response = await client.GetAsync(trimmed.TrimStart('/'), ct);
                    if (response.IsSuccessStatusCode)
                    {
                        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
                        bmp = CreateClonedBitmap(bytes);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch
        {
            bmp?.Dispose();
            return;
        }

        if (bmp is null)
            return;

        if (ct.IsCancellationRequested || IsDisposed || pb.IsDisposed || pb.Parent is null)
        {
            bmp.Dispose();
            return;
        }

        pb.Image?.Dispose();
        pb.Image = bmp;
    }

    private static Bitmap CreateClonedBitmap(byte[] bytes)
    {
        using var ms = new MemoryStream(bytes);
        using var loaded = Image.FromStream(ms);
        return new Bitmap(loaded);
    }

    private static AntdUI.TTypeMini MapBatchStatus(BatchStatus status) => status switch
    {
        BatchStatus.Available => AntdUI.TTypeMini.Success,
        BatchStatus.OnGoing => AntdUI.TTypeMini.Primary,
        BatchStatus.NotAvailable => AntdUI.TTypeMini.Warn,
        _ => AntdUI.TTypeMini.Default
    };

    private int? GetSelectedBatchId() => _selectedBatchId;

    private void OpenSelectedBatch()
    {
        var batchId = GetSelectedBatchId();
        if (batchId.HasValue)
        {
            BatchSelected?.Invoke(this, batchId.Value);
        }
    }

    private void ShowBatchDetails(int batchId)
    {
        using var detailsForm = ActivatorUtilities.CreateInstance<BatchDetailsForm>(_serviceProvider, batchId);
        detailsForm.ShowDialog(FindForm());
    }
}
