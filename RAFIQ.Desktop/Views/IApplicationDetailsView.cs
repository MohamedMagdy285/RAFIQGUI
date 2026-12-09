using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Desktop.Views;

public interface IApplicationDetailsView
{
    void DisplayApplication(ApplicationResponse application);
    bool IsActionable { set; }
    bool IsLoading { set; }
    string ErrorMessage { set; }

    event EventHandler? LoadRequested;
    event EventHandler? SaveResumeRequested;
    event EventHandler? OpenResumeRequested;
    event EventHandler? ApproveRequested;
    event EventHandler? RejectRequested;
    event EventHandler? CloseRequested;

    bool ConfirmAction(string prompt);
    void SaveResumeFile(ResumeFileResult resume);
    void OpenResumeInDefaultViewer(ResumeFileResult resume);
    void ShowInfoMessage(string message);
    void MarkChanged();
    void CloseDetails();
}
