using RAFIQ.Core.Enums;

namespace RAFIQ.Desktop.Views;

public interface IBatchScheduleCreateView
{
    DaysOfWeek SelectedDay { get; }
    TimeSpan StartTime { get; }
    TimeSpan EndTime { get; }
    string BatchIdText { get; }

    string ErrorMessage { set; }
    bool IsLoading { set; }

    event EventHandler? SubmitRequested;
    event EventHandler? CancelRequested;

    void ShowSuccessAndClose(string message);
    void CloseForm();
}
