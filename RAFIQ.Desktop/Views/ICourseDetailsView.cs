using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Desktop.Views;

public interface ICourseDetailsView
{
    void DisplayCourse(OnlineCourseResponse course);
    bool IsEnrollVisible { set; }
    bool IsLoading { set; }
    string ErrorMessage { set; }

    event EventHandler? LoadRequested;
    event EventHandler? EnrollClicked;
    event EventHandler? WatchLessonVideoRequested;
    event EventHandler? BackRequested;

    bool ConfirmEnrollment(string prompt);
    void ShowInfoMessage(string message);
    void OpenLessonVideoForm();
    void CloseDetails();
}

