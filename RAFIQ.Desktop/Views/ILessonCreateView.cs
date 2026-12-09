namespace RAFIQ.Desktop.Views;

public interface ILessonCreateView
{
    string LessonTitle { get; }
    string Description { get; }
    string? VideoFilePath { get; }
    string SectionIdText { get; }

    string ErrorMessage { set; }
    bool IsLoading { set; }

    event EventHandler? SubmitRequested;
    event EventHandler? CancelUploadRequested;
    event EventHandler? CancelRequested;

    void UpdateUploadProgress(int percentage, string statusMessage);
    void ShowSuccessAndClose(string message);
    void CloseForm();
}
