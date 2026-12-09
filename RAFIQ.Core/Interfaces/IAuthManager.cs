using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Core.Interfaces;

public interface IAuthManager
{
    bool IsAuthenticated { get; }
    UserResponse? CurrentUser { get; }
    string? Token { get; }
    bool IsTokenExpired { get; }
    IReadOnlyCollection<string> Roles { get; }

    event EventHandler? AuthStateChanged;

    bool IsInRole(string role);
    void SetSession(UserResponse user);
    void ClearSession();
}

