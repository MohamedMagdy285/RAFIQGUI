using Microsoft.Extensions.DependencyInjection;
using RAFIQ.Core.Constants;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Forms.Main;

namespace RAFIQ.Desktop.Navigation;

public class RoleRouter : IRoleRouter
{
    private readonly IAuthManager _authManager;
    private readonly IServiceProvider _serviceProvider;

    public RoleRouter(IAuthManager authManager, IServiceProvider serviceProvider)
    {
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    public Type ResolveMainFormType()
    {
        var roles = _authManager.Roles;

        if (roles.Count == 0)
            return typeof(RestrictedMainForm);

        if (roles.Count > 1)
            return typeof(MultiRoleMainForm);

        var singleRole = roles.First();
        return singleRole switch
        {
            AppRoles.Student => typeof(StudentMainForm),
            AppRoles.Instructor => typeof(InstructorMainForm),
            AppRoles.Admin => typeof(AdminMainForm),
            _ => typeof(RestrictedMainForm)
        };
    }

    public Form CreateMainForm()
    {
        var formType = ResolveMainFormType();
        return (Form)_serviceProvider.GetRequiredService(formType);
    }
}

