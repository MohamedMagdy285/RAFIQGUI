namespace RAFIQ.Desktop.Views;

public interface ISectionCreateView
{
    string SectionTitle { get; }
    bool IsBonus { get; }
    string CourseIdText { get; }

    string ErrorMessage { set; }
    bool IsLoading { set; }

    event EventHandler? SubmitRequested;
    event EventHandler? CancelRequested;

    void ShowSuccessAndClose(string message);
    void CloseForm();
}
