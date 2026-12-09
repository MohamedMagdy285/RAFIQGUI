using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Desktop.Views;

public interface IApplicationListView
{
    void SetApplications(IReadOnlyList<ApplicationResponse> applications);
    string ErrorMessage { set; }
    string EmptyMessage { set; }
    bool IsLoading { set; }

    event EventHandler? LoadRequested;
    event EventHandler<int>? ApplicationSelected;
}
