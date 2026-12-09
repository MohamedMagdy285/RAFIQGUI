using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Desktop.Views;

public interface IBatchListView
{
    void SetBatches(IReadOnlyList<BatchResponse> batches);
    string ErrorMessage { set; }
    string EmptyMessage { set; }
    bool IsLoading { set; }

    event EventHandler? LoadRequested;
    event EventHandler<int>? BatchSelected;
}

