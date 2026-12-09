using RAFIQ.Core.Enums;

namespace RAFIQ.Desktop.Views;

public interface IBatchCreateView
{
    string CourseTitle { get; }
    string Description { get; }
    string RoundText { get; }
    DateTime StartDate { get; }
    DateTime EndDate { get; }
    string LocationName { get; }
    string GoogleMapsUrl { get; }
    string PriceText { get; }
    BatchStatus SelectedStatus { get; }
    string MaxCapacityText { get; }
    string CourseCategoryIdText { get; }
    string InstructorId { get; }
    string? ThumbnailFilePath { get; }

    string ErrorMessage { set; }
    bool IsLoading { set; }

    event EventHandler? SubmitRequested;
    event EventHandler? CancelRequested;

    void ShowSuccessAndClose(string message);
    void CloseForm();
}
