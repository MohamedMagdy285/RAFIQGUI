using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Desktop.Views;

public interface IBatchDetailsView
{
    void DisplayBatch(BatchResponse batch);
    bool IsEnrollVisible { set; }
    bool IsLoading { set; }
    string ErrorMessage { set; }

    event EventHandler? LoadRequested;
    event EventHandler? EnrollClicked;
    event EventHandler? BackRequested;

    bool ConfirmEnrollment(string prompt);
    void ShowInfoMessage(string message);
    void CloseDetails();
}

