using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Desktop.Views;

public interface ICourseListView
{
    void SetCourses(IReadOnlyList<OnlineCourseResponse> courses);
    string ErrorMessage { set; }
    string EmptyMessage { set; }
    bool IsLoading { set; }

    event EventHandler? LoadRequested;
    event EventHandler<int>? CourseSelected;
}

