using System.Security.Claims;
using System.Text;
using System.Text.Json;
using RAFIQ.Core.Constants;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;

namespace RAFIQ.Services.Authentication;

public class AuthManager : IAuthManager
{
    private static readonly string[] RoleClaimKeys =
    [
        ClaimTypes.Role,
        "role",
        "roles"
    ];

    private readonly object _lock = new();
    private UserResponse? _currentUser;
    private DateTime? _tokenExpiresAtUtc;
    private IReadOnlyCollection<string> _roles = Array.Empty<string>();

    public event EventHandler? AuthStateChanged;

    public bool IsAuthenticated
    {
        get
        {
            lock (_lock)
            {
                return _currentUser is not null && !string.IsNullOrWhiteSpace(_currentUser.Token);
            }
        }
    }

    public UserResponse? CurrentUser
    {
        get
        {
            lock (_lock)
            {
                return _currentUser;
            }
        }
    }

    public string? Token
    {
        get
        {
            lock (_lock)
            {
                return _currentUser?.Token;
            }
        }
    }

    public bool IsTokenExpired
    {
        get
        {
            lock (_lock)
            {
                if (_currentUser is null || string.IsNullOrWhiteSpace(_currentUser.Token))
                    return false;

                if (_tokenExpiresAtUtc.HasValue)
                    return DateTime.UtcNow >= _tokenExpiresAtUtc.Value;

                // If exp cannot be read, let the backend decide on the next request.
                return false;
            }
        }
    }

    public IReadOnlyCollection<string> Roles
    {
        get
        {
            lock (_lock)
            {
                return _roles;
            }
        }
    }

    public bool IsInRole(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
            return false;

        lock (_lock)
        {
            return _roles.Contains(role, StringComparer.OrdinalIgnoreCase);
        }
    }

    public void SetSession(UserResponse user)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (string.IsNullOrWhiteSpace(user.Token))
            throw new ArgumentException("Authentication response does not contain a JWT token.", nameof(user));

        var (expiresAtUtc, roles) = ReadJwtMetadata(user.Token);

        lock (_lock)
        {
            _currentUser = user;
            _tokenExpiresAtUtc = expiresAtUtc;
            _roles = roles;
        }

        AuthStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ClearSession()
    {
        bool wasAuthenticated;

        lock (_lock)
        {
            wasAuthenticated = _currentUser is not null;
            _currentUser = null;
            _tokenExpiresAtUtc = null;
            _roles = Array.Empty<string>();
        }

        if (wasAuthenticated)
        {
            AuthStateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Reads 'exp' and recognized role claims from the JWT payload for UI navigation only.
    /// This does NOT perform cryptographic validation; the backend remains authoritative.
    /// </summary>
    private static (DateTime? ExpiresAtUtc, IReadOnlyCollection<string> Roles) ReadJwtMetadata(string token)
    {
        DateTime? expiresAtUtc = null;
        var recognizedRoles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3)
                return (null, Array.Empty<string>());

            var payload = parts[1]
                .Replace('-', '+')
                .Replace('_', '/');

            switch (payload.Length % 4)
            {
                case 2:
                    payload += "==";
                    break;
                case 3:
                    payload += "=";
                    break;
            }

            var bytes = Convert.FromBase64String(payload);
            var json = Encoding.UTF8.GetString(bytes);

            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return (null, Array.Empty<string>());

            foreach (var property in doc.RootElement.EnumerateObject())
            {
                if (property.Name.Equals("exp", StringComparison.Ordinal) &&
                    property.Value.TryGetInt64(out var expUnixSeconds))
                {
                    expiresAtUtc = DateTimeOffset.FromUnixTimeSeconds(expUnixSeconds).UtcDateTime;
                    continue;
                }

                if (IsRoleClaimKey(property.Name))
                {
                    ExtractRecognizedRoles(property.Value, recognizedRoles);
                }
            }
        }
        catch
        {
            // Ignore malformed payload; never assign a default role.
            return (null, Array.Empty<string>());
        }

        return (expiresAtUtc, recognizedRoles.ToArray());
    }

    private static bool IsRoleClaimKey(string key)
    {
        foreach (var candidate in RoleClaimKeys)
        {
            if (string.Equals(key, candidate, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static void ExtractRecognizedRoles(JsonElement element, HashSet<string> target)
    {
        if (element.ValueKind == JsonValueKind.String)
        {
            if (AppRoles.TryNormalize(element.GetString(), out var normalized))
                target.Add(normalized);
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String &&
                    AppRoles.TryNormalize(item.GetString(), out var normalized))
                {
                    target.Add(normalized);
                }
            }
        }
    }
}
