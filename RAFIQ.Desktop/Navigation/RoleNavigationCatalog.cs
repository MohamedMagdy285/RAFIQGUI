using RAFIQ.Core.Constants;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.UserControls;

namespace RAFIQ.Desktop.Navigation;

public static class RoleNavigationCatalog
{
    public static readonly NavItemDefinition Overview = new(
        "overview",
        "Overview",
        "General",
        "Welcome to your RAFIQ workspace. Use the sidebar to navigate available features.");

    public static readonly NavItemDefinition BrowseBatches = new(
        "batches",
        "Browse Batches",
        "Catalog",
        "Browse available in-person batches and view batch schedules (Step 3).");

    public static readonly NavItemDefinition BrowseCourses = new(
        "courses",
        "Browse Online Courses",
        "Catalog",
        "Browse available online courses and view course details (Step 4).");

    public static readonly NavItemDefinition CreateOnlineCourse = new(
        "create-course",
        "Create Online Course",
        "Instructor",
        "Create a new online course with thumbnail upload (Step 6).");

    public static readonly NavItemDefinition AddSection = new(
        "add-section",
        "Add Section",
        "Instructor",
        "Add a new section to an existing online course (Step 6).");

    public static readonly NavItemDefinition AddLesson = new(
        "add-lesson",
        "Add Lesson (Video)",
        "Instructor",
        "Upload a new video lesson to a course section (Step 6).");

    public static readonly NavItemDefinition CreateBatch = new(
        "create-batch",
        "Create Batch",
        "Admin",
        "Create a new in-person batch with thumbnail upload (Step 7).");

    public static readonly NavItemDefinition AddBatchSchedule = new(
        "add-batch-schedule",
        "Add Batch Schedule",
        "Admin",
        "Add a weekly schedule slot to an existing batch (Step 7).");

    public static readonly NavItemDefinition InstructorApplications = new(
        "instructor-applications",
        "Instructor Applications",
        "Admin",
        "Review instructor applications, download resumes, and approve or reject applicants.");

    public static readonly NavItemDefinition ReportsStatistics = new(
        "reports-statistics",
        "Reports & Statistics",
        "Admin",
        "View course and batch statistics, charts, and summary reports.");

    public static readonly NavItemDefinition WatchLessonVideo = new(
        "lesson-video",
        "Watch Lesson Video",
        "Account",
        "Retrieve and open a lesson video by Lesson ID (Step 8).");

    public static readonly NavItemDefinition ApplyAsInstructor = new(
        "instructor-apply",
        "Apply as Instructor",
        "Account",
        "Submit an instructor application with your resume (Step 8).");

    public static readonly NavItemDefinition LiveNotifications = new(
        "live-notifications",
        "Live Notifications",
        "Account",
        "Connect to the RAFIQ TCP Notification Server for real-time batch and course announcements.");

    public static IReadOnlyList<NavItemDefinition> GetItemsForUser(IAuthManager authManager)
    {
        ArgumentNullException.ThrowIfNull(authManager);

        var isInstructor = authManager.IsInRole(AppRoles.Instructor);
        var isAdmin = authManager.IsInRole(AppRoles.Admin);

        var items = new List<NavItemDefinition>
        {
            Overview,
            BrowseBatches,
            BrowseCourses
        };

        if (isInstructor)
        {
            items.Add(CreateOnlineCourse);
            items.Add(AddSection);
            items.Add(AddLesson);
        }

        if (isAdmin)
        {
            items.Add(CreateBatch);
            items.Add(AddBatchSchedule);
            items.Add(InstructorApplications);
            items.Add(ReportsStatistics);
        }

        // Available to all authenticated users.
        items.Add(WatchLessonVideo);
        items.Add(LiveNotifications);

        // Exclude Apply as Instructor whenever the user already holds the Instructor role.
        if (!isInstructor)
        {
            items.Add(ApplyAsInstructor);
        }

        return items;
    }
}

