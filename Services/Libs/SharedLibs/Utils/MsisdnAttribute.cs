using System.ComponentModel.DataAnnotations;

namespace SharedLibs.Utils;

using System;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class MsisdnAttribute() : DataTypeAttribute(DataType.PhoneNumber)
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string val)
        {
            return new ValidationResult(
                "Phone number is invalid");
        }

        if (string.IsNullOrWhiteSpace(val))
        {
            return new ValidationResult("Phone number cannot be empty.");
        }

        string sanitized = val.Replace("+", "").Replace(" ", "");

        if (!ulong.TryParse(sanitized, out _))
            return new ValidationResult("Phone number must contain only digits.");

        return ValidationResult.Success;
    }
}