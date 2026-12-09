using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RAFIQ.Desktop.Forms.Auth;
using RAFIQ.Desktop.Forms.Batch;
using RAFIQ.Desktop.Forms.Instructor;
using RAFIQ.Desktop.Forms.Main;
using RAFIQ.Desktop.Forms.OnlineCourse;
using RAFIQ.Desktop.Navigation;
using RAFIQ.Desktop.UserControls;
using RAFIQ.Services.Configuration;
using RAFIQ.Services.Network;

namespace RAFIQ.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        AntdUI.Localization.DefaultLanguage = "en-US";
        AntdUI.Config.TextRenderingHighQuality = true;
        AntdUI.Config.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var apiBaseUrl = configuration["ApiSettings:BaseUrl"];
        if (string.IsNullOrWhiteSpace(apiBaseUrl))
        {
            MessageBox.Show(
                "ApiSettings:BaseUrl is missing in appsettings.json.",
                "Configuration Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddRafiqServices(apiBaseUrl);

        services.AddTransient<IRoleRouter, RoleRouter>();

        services.AddTransient<LoginForm>();
        services.AddTransient<RegisterForm>();
        services.AddTransient<MainForm>();
        services.AddTransient<StudentMainForm>();
        services.AddTransient<InstructorMainForm>();
        services.AddTransient<AdminMainForm>();
        services.AddTransient<MultiRoleMainForm>();
        services.AddTransient<RestrictedMainForm>();
        services.AddTransient<BatchListControl>();
        services.AddTransient<BatchCreateForm>();
        services.AddTransient<BatchScheduleCreateForm>();
        services.AddTransient<CourseListControl>();
        services.AddTransient<CourseCreateForm>();
        services.AddTransient<SectionCreateForm>();
        services.AddTransient<LessonCreateForm>();
        services.AddTransient<LessonVideoForm>();
        services.AddTransient<InstructorApplicationForm>();
        services.AddTransient<InstructorApplicationControl>();
        services.AddTransient<InstructorApplicationsControl>();
        services.AddTransient<ReportsStatisticsControl>();
        services.AddTransient<AdminDashboardControl>();
        services.AddTransient<RafiqTcpClient>();
        services.AddTransient<TcpNotificationsControl>();

        using var serviceProvider = services.BuildServiceProvider();

        var loginForm = serviceProvider.GetRequiredService<LoginForm>();
        Application.Run(loginForm);
    }
}