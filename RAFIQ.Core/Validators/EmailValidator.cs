using System.Text.RegularExpressions;

namespace RAFIQ.Core.Validators;

public static partial class EmailValidator
{
    private const string Pattern = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";

    [GeneratedRegex(Pattern, RegexOptions.Compiled)]
    private static partial Regex EmailRegex();

    public static ValidationResult Validate(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return ValidationResult.Failure("Email is required.");

        if (!EmailRegex().IsMatch(email.Trim()))
            return ValidationResult.Failure("Please enter a valid email address.");

        return ValidationResult.Success();
    }
}

