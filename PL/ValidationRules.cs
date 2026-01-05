using System;
using System.Globalization;
using System.Windows.Controls;

namespace PL;

/// <summary>
/// Validates that input is a valid positive integer.
/// </summary>
public class PositiveIntegerValidationRule : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return new ValidationResult(false, "Value cannot be empty.");
        }

        if (!int.TryParse(value.ToString(), out int result))
        {
            return new ValidationResult(false, "Please enter a valid integer number.");
        }

        if (result <= 0)
        {
            return new ValidationResult(false, "Value must be positive.");
        }

        return ValidationResult.ValidResult;
    }
}

/// <summary>
/// Validates that input is a valid positive double (decimal number).
/// </summary>
public class PositiveDoubleValidationRule : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return new ValidationResult(false, "Value cannot be empty.");
        }

        if (!double.TryParse(value.ToString(), NumberStyles.Any, cultureInfo, out double result))
        {
            return new ValidationResult(false, "Please enter a valid decimal number.");
        }

        if (result <= 0)
        {
            return new ValidationResult(false, "Value must be positive.");
        }

        return ValidationResult.ValidResult;
    }
}

/// <summary>
/// Validates that input is a non-empty string.
/// </summary>
public class NonEmptyStringValidationRule : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return new ValidationResult(false, "Value cannot be empty.");
        }

        return ValidationResult.ValidResult;
    }
}
