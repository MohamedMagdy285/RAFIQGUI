using System.Text.RegularExpressions;

namespace RAFIQ.Core.Validators;

public static partial class PasswordValidator
{
    private const string Pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&.#^()_\-+=])[A-Za-z\d@$!%*?&.#^()_\-+=]{8,}$";

    [GeneratedRegex(Pattern, RegexOptions.Compiled)]
    private static partial Regex PasswordRegex();

    public static ValidationResult Validate(string? password)
    {
        if (string.IsNullOrEmpty(password))
            return ValidationResult.Failure("Password is required.");

        if (!PasswordRegex().IsMatch(password))
            return ValidationResult.Failure("Password must be at least 8 characters and include uppercase, lowercase, digit, and special character (@$!%*?&.#^()_-+=).");

        return ValidationResult.Success();
    }
}

