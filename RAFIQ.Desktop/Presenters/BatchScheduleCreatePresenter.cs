using System.Globalization;
using RAFIQ.Core.Constants;
using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class BatchScheduleCreatePresenter : PresenterBase
{
    private readonly IBatchScheduleCreateView _view;
    private readonly IBatchService _batchService;
    private readonly IAuthManager _authManager;
    private bool _isSubmitting;

    public BatchScheduleCreatePresenter(
        IBatchScheduleCreateView view,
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
            _view.ErrorMessage = "Only users with the Admin role can add batch schedules.";
            return;
        }

        if (!int.TryParse(_view.BatchIdText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var batchId) || batchId < 1)
        {
            _view.ErrorMessage = "Batch ID must be a positive integer (>= 1).";
            return;
        }

        if (_view.EndTime <= _view.StartTime)
        {
            _view.ErrorMessage = "End Time must be later than Start Time.";
            return;
        }

        _isSubmitting = true;
        _view.IsLoading = true;

        try
        {
            BatchScheduleResponse? created = null;
            var request = new CreateBatchScheduleRequest
            {
                Day = _view.SelectedDay,
                StartTime = _view.StartTime,
                EndTime = _view.EndTime,
                BatchId = batchId
            };

            var success = await ExecuteApiAsync(
                apiCall: async () => { created = await _batchService.CreateBatchScheduleAsync(request); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success && created is not null)
            {
                _view.ShowSuccessAndClose(
                    $"Batch schedule added successfully.\n\nSchedule ID: {created.Id}\nBatch ID: {created.BatchId}\nDay: {created.Day} ({created.StartTime} - {created.EndTime})");
            }
        }
        finally
        {
            _isSubmitting = false;
            _view.IsLoading = false;
        }
    }
}
