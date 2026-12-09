using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class BatchListPresenter : PresenterBase
{
    private readonly IBatchListView _view;
    private readonly IBatchService _batchService;
    private bool _isLoading;

    public BatchListPresenter(IBatchListView view, IBatchService batchService)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _batchService = batchService ?? throw new ArgumentNullException(nameof(batchService));

        _view.LoadRequested += OnLoadRequested;
    }

    private async void OnLoadRequested(object? sender, EventArgs e)
    {
        if (_isLoading)
            return;

        _isLoading = true;
        _view.ErrorMessage = string.Empty;
        _view.EmptyMessage = string.Empty;
        _view.IsLoading = true;

        try
        {
            IReadOnlyList<BatchResponse> batches = Array.Empty<BatchResponse>();
            var success = await ExecuteApiAsync(
                apiCall: async () => { batches = await _batchService.GetBatchesAsync(); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success)
            {
                _view.SetBatches(batches);
                if (batches.Count == 0)
                    _view.EmptyMessage = "No batches are currently available.";
            }
        }
        finally
        {
            _isLoading = false;
            _view.IsLoading = false;
        }
    }
}

