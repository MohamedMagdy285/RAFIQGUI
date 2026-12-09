namespace RAFIQ.Desktop.Navigation;

public interface IRoleRouter
{
    Type ResolveMainFormType();
    Form CreateMainForm();
}

