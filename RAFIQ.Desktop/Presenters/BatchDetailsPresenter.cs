using RAFIQ.Core.Constants;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class BatchDetailsPresenter : PresenterBase
{
    private readonly IBatchDetailsView _view;
    private readonly IBatchService _batchService;
    private readonly IAuthManager _authManager;
    private readonly int _batchId;
    private bool _isLoading;
    private bool _isEnrolling;

    public BatchDetailsPresenter(
        IBatchDetailsView view,
        IBatchService batchService,
        IAuthManager authManager,
        int batchId)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _batchService = batchService ?? throw new ArgumentNullException(nameof(batchService));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));
        _batchId = batchId;

        _view.IsEnrollVisible = _authManager.IsInRole(AppRoles.Student);
        _view.LoadRequested += OnLoadRequested;
        _view.EnrollClicked += OnEnrollClicked;
        _view.BackRequested += (_, _) => _view.CloseDetails();
    }

    private async void OnLoadRequested(object? sender, EventArgs e)
    {
        if (_isLoading)
            return;

        _isLoading = true;
        _view.ErrorMessage = string.Empty;
        _view.IsLoading = true;

        try
        {
            BatchResponse? batch = null;
            var success = await ExecuteApiAsync(
                apiCall: async () => { batch = await _batchService.GetBatchByIdAsync(_batchId); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success && batch is not null)
            {
                _view.DisplayBatch(batch);
            }
        }
        finally
        {
            _isLoading = false;
            _view.IsLoading = false;
        }
    }

    private async void OnEnrollClicked(object? sender, EventArgs e)
    {
        if (_isLoading || _isEnrolling)
            return;

        if (!_authManager.IsInRole(AppRoles.Student))
        {
            _view.ErrorMessage = "Only users with the Student role can enroll in batches.";
            return;
        }

        if (!_view.ConfirmEnrollment("Are you sure you want to enroll in this batch?"))
            return;

        _isEnrolling = true;
        _view.ErrorMessage = string.Empty;
        _view.IsLoading = true;

        try
        {
            BatchEnrollmentResponse? enrollment = null;
            var success = await ExecuteApiAsync(
                apiCall: async () => { enrollment = await _batchService.EnrollInBatchAsync(_batchId); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success && enrollment is not null)
            {
                _view.ShowInfoMessage(
                    $"Enrolled in batch successfully.\n\n" +
                    $"Enrollment ID: {enrollment.Id}\n" +
                    $"Batch ID: {enrollment.BatchId}\n" +
                    $"Status: {enrollment.EnrollmentStatus}\n" +
                    $"Created At: {enrollment.CreatedAt:yyyy-MM-dd HH:mm}");
            }
        }
        finally
        {
            _isEnrolling = false;
            _view.IsLoading = false;
        }
    }
}
