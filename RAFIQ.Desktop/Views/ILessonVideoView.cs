namespace RAFIQ.Desktop.Views;

public interface ILessonVideoView
{
    string LessonIdText { get; }

    string VideoResultText { set; }
    bool CanOpenInBrowser { set; }
    string ErrorMessage { set; }
    bool IsLoading { set; }

    event EventHandler? FetchVideoRequested;
    event EventHandler? OpenInBrowserRequested;
    event EventHandler? CloseRequested;

    void OpenUrlInBrowser(string url);
    void CloseForm();
}
