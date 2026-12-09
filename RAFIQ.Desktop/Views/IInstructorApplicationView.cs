using RAFIQ.Core.Enums;

namespace RAFIQ.Desktop.Views;

public interface IInstructorApplicationView
{
    string? ResumeFilePath { get; }
    WorkPreference SelectedWorkPreference { get; }
    string JobRoleIdText { get; }

    string ErrorMessage { set; }
    bool IsLoading { set; }

    event EventHandler? SubmitRequested;
    event EventHandler? CancelRequested;

    void ShowSuccessAndClose(string message);
    void CloseForm();
}
