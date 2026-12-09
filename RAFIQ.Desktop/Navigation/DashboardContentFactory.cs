using Microsoft.Extensions.DependencyInjection;
using RAFIQ.Core.Constants;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Forms.Batch;
using RAFIQ.Desktop.Forms.OnlineCourse;
using RAFIQ.Desktop.UserControls;

namespace RAFIQ.Desktop.Navigation;

internal static class DashboardContentFactory
{
    public static Control? Create(IServiceProvider serviceProvider, string sectionKey)
    {
        var authManager = serviceProvider.GetRequiredService<IAuthManager>();

        return sectionKey.ToLowerInvariant() switch
        {
            "overview" when authManager.IsInRole(AppRoles.Admin) =>
                serviceProvider.GetRequiredService<AdminDashboardControl>(),
            "batches" => serviceProvider.GetRequiredService<BatchListControl>(),
            "courses" => serviceProvider.GetRequiredService<CourseListControl>(),
            "create-course" when authManager.IsInRole(AppRoles.Instructor) => new ActionLauncherControl(
                "Create Online Course",
                "Create a new online course with title, description, price, category ID, and an optional thumbnail image.",
                "Open Create Course Form",
                owner =>
                {
                    using var form = serviceProvider.GetRequiredService<CourseCreateForm>();
                    form.ShowDialog(owner);
                }),
            "add-section" when authManager.IsInRole(AppRoles.Instructor) => new ActionLauncherControl(
                "Add Course Section",
                "Add a new section (or bonus section) to an existing online course by Course ID.",
                "Open Add Section Form",
                owner =>
                {
                    using var form = serviceProvider.GetRequiredService<SectionCreateForm>();
                    form.ShowDialog(owner);
                }),
            "add-lesson" when authManager.IsInRole(AppRoles.Instructor) => new ActionLauncherControl(
                "Add Video Lesson",
                "Upload a new video lesson to an existing course section by Section ID.",
                "Open Add Lesson Form",
                owner =>
                {
                    using var form = serviceProvider.GetRequiredService<LessonCreateForm>();
                    form.ShowDialog(owner);
                }),
            "create-batch" when authManager.IsInRole(AppRoles.Admin) => new ActionLauncherControl(
                "Create Batch",
                "Create a new in-person batch with schedule dates, location, capacity, and thumbnail snapshot.",
                "Open Create Batch Form",
                owner =>
                {
                    using var form = serviceProvider.GetRequiredService<BatchCreateForm>();
                    form.ShowDialog(owner);
                }),
            "add-batch-schedule" when authManager.IsInRole(AppRoles.Admin) => new ActionLauncherControl(
                "Add Batch Schedule",
                "Add a weekly day and time slot to an existing batch by Batch ID.",
                "Open Add Batch Schedule Form",
                owner =>
                {
                    using var form = serviceProvider.GetRequiredService<BatchScheduleCreateForm>();
                    form.ShowDialog(owner);
                }),
            "instructor-applications" when authManager.IsInRole(AppRoles.Admin) =>
                serviceProvider.GetRequiredService<InstructorApplicationsControl>(),
            "reports-statistics" when authManager.IsInRole(AppRoles.Admin) =>
                serviceProvider.GetRequiredService<ReportsStatisticsControl>(),
            "lesson-video" when authManager.IsAuthenticated => new ActionLauncherControl(
                "Watch Lesson Video",
                "Retrieve a lesson video URL by Lesson ID and open it in your default browser.",
                "Open Lesson Video Form",
                owner =>
                {
                    using var form = serviceProvider.GetRequiredService<LessonVideoForm>();
                    form.ShowDialog(owner);
                }),
            "instructor-apply" when authManager.IsAuthenticated && !authManager.IsInRole(AppRoles.Instructor) =>
                serviceProvider.GetRequiredService<InstructorApplicationControl>(),
            "live-notifications" when authManager.IsAuthenticated =>
                serviceProvider.GetRequiredService<TcpNotificationsControl>(),
            _ => null
        };
    }
}
