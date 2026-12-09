using System.Globalization;
using RAFIQ.Core.Constants;
using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class BatchCreatePresenter : PresenterBase
{
    private readonly IBatchCreateView _view;
    private readonly IBatchService _batchService;
    private readonly IAuthManager _authManager;
    private bool _isSubmitting;

    public BatchCreatePresenter(
        IBatchCreateView view,
        IBatchService batchService,
        IAuthManager authManager)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _batchService = batchService ?? throw new ArgumentNullException(nameof(batchService));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));

        _view.SubmitRequested += OnSubmitRequested;
        _view.CancelRequested += (_, _) => _view.CloseForm();
    }

    private async void OnSubmitRequested(object? sender, EventArgs e)
    {
        if (_isSubmitting)
            return;

        _view.ErrorMessage = string.Empty;

        if (!_authManager.IsInRole(AppRoles.Admin))
        {
            _view.ErrorMessage = "Only users with the Admin role can create batches.";
            return;
        }

        var title = _view.CourseTitle.Trim();
        var description = _view.Description.Trim();
        var locationName = _view.LocationName.Trim();
        var mapsUrl = _view.GoogleMapsUrl.Trim();
        var instructorId = _view.InstructorId.Trim();
        var thumbnailPath = _view.ThumbnailFilePath?.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            _view.ErrorMessage = "Course title is required.";
            return;
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            _view.ErrorMessage = "Description is required.";
            return;
        }

        if (!int.TryParse(_view.RoundText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var round) || round < 1)
        {
            _view.ErrorMessage = "Round must be a positive integer (>= 1).";
            return;
        }

        if (_view.EndDate.Date < _view.StartDate.Date)
        {
            _view.ErrorMessage = "End Date cannot be earlier than Start Date.";
            return;
        }

        if (string.IsNullOrWhiteSpace(locationName))
        {
            _view.ErrorMessage = "Location Name is required.";
            return;
        }

        if (string.IsNullOrWhiteSpace(mapsUrl))
        {
            _view.ErrorMessage = "Google Maps URL is required.";
            return;
        }

        if (!double.TryParse(_view.PriceText.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var price) || price < 0)
        {
            _view.ErrorMessage = "Please enter a valid non-negative price.";
            return;
        }

        if (!int.TryParse(_view.MaxCapacityText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var maxCapacity) || maxCapacity < 1)
        {
            _view.ErrorMessage = "Max Capacity must be a positive integer (>= 1).";
            return;
        }

        if (!int.TryParse(_view.CourseCategoryIdText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var categoryId) || categoryId < 1)
        {
            _view.ErrorMessage = "Course Category ID must be a positive integer (>= 1).";
            return;
        }

        if (string.IsNullOrWhiteSpace(instructorId))
        {
            _view.ErrorMessage = "Instructor ID is required.";
            return;
        }

        if (!string.IsNullOrWhiteSpace(thumbnailPath) && !File.Exists(thumbnailPath))
        {
            _view.ErrorMessage = "The selected thumbnail file does not exist.";
            return;
        }

        _isSubmitting = true;
        _view.IsLoading = true;

        try
        {
            BatchResponse? created = null;
            var request = new CreateBatchRequest
            {
                CourseTitle = title,
                Description = description,
                Round = round,
                StartDate = _view.StartDate,
                EndDate = _view.EndDate,
                LocationName = locationName,
                GoogleMapsURL = mapsUrl,
                Price = price,
                BatchStatus = _view.SelectedStatus,
                MaxCapacity = maxCapacity,
                CourseCategoryId = categoryId,
                InstructorId = instructorId,
                ThumbnailSnapshotFilePath = string.IsNullOrWhiteSpace(thumbnailPath) ? null : thumbnailPath
            };

            var success = await ExecuteApiAsync(
                apiCall: async () => { created = await _batchService.CreateBatchAsync(request); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success && created is not null)
            {
                _view.ShowSuccessAndClose(
                    $"Batch created successfully.\n\nBatch ID: {created.Id}\nTitle: {created.CourseTitle}\nRound: {created.Round}");
            }
        }
        finally
        {
            _isSubmitting = false;
            _view.IsLoading = false;
        }
    }
}
