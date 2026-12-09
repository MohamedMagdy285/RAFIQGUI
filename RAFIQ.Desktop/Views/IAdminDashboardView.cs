using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Desktop.Views;

public interface IAdminDashboardView
{
    void DisplayDashboard(AdminDashboardResponse dashboard);
    bool IsLoading { set; }
    string ErrorMessage { set; }
    string EmptyMessage { set; }

    event EventHandler? LoadRequested;
}
