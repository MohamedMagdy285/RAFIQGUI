namespace RAFIQ.Core.Constants;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Instructor = "Instructor";
    public const string Student = "Student";

    public static readonly IReadOnlyList<string> AllRecognized =
    [
        Admin,
        Instructor,
        Student
    ];

    public static bool TryNormalize(string? role, out string normalizedRole)
    {
        if (!string.IsNullOrWhiteSpace(role))
        {
            var trimmed = role.Trim();
            foreach (var known in AllRecognized)
            {
                if (string.Equals(trimmed, known, StringComparison.OrdinalIgnoreCase))
                {
                    normalizedRole = known;
                    return true;
                }
            }
        }

        normalizedRole = string.Empty;
        return false;
    }
}

