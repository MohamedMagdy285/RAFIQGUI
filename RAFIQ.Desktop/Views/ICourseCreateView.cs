namespace RAFIQ.Desktop.Views;

public interface ICourseCreateView
{
    string CourseTitle { get; }
    string Description { get; }
    string? ThumbnailFilePath { get; }
    string PriceText { get; }
    string CategoryIdText { get; }

    string ErrorMessage { set; }
    bool IsLoading { set; }

    event EventHandler? SubmitRequested;
    event EventHandler? CancelRequested;

    void ShowSuccessAndClose(string message);
    void CloseForm();
}
