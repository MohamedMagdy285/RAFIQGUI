using System.Text.RegularExpressions;

namespace RAFIQ.Core.Validators;

public static partial class PhoneValidator
{
    private const string Pattern = @"^01[0125][0-9]{8}$";

    [GeneratedRegex(Pattern, RegexOptions.Compiled)]
    private static partial Regex PhoneRegex();

    public static ValidationResult Validate(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return ValidationResult.Failure("Phone number is required.");

        if (!PhoneRegex().IsMatch(phoneNumber.Trim()))
            return ValidationResult.Failure("Phone number must be a valid Egyptian mobile number (010, 011, 012, or 015 followed by 8 digits).");

        return ValidationResult.Success();
    }
}

