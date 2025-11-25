using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace EUC.Assignment.Contracts.Validation;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class BirthNumberRequiredAttribute : ValidationAttribute
{
    private readonly string _hasNoBirthNumberPropertyName;

    public BirthNumberRequiredAttribute(string hasNoBirthNumberPropertyName)
    {
        _hasNoBirthNumberPropertyName = hasNoBirthNumberPropertyName
            ?? throw new ArgumentNullException(nameof(hasNoBirthNumberPropertyName));
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        PropertyInfo flagProperty = validationContext.ObjectType
            .GetProperty(_hasNoBirthNumberPropertyName);

        if (flagProperty == null || flagProperty.PropertyType != typeof(bool))
        {
            throw new InvalidOperationException(
                $"Property '{_hasNoBirthNumberPropertyName}' (bool) has not been found on type '{validationContext.ObjectType.Name}'.");
        }

        bool hasNoBirthNumber = (bool)flagProperty.GetValue(validationContext.ObjectInstance)!;

        if (!hasNoBirthNumber && string.IsNullOrWhiteSpace(value as string))
        {
            var errorMessage = FormatErrorMessage(validationContext.DisplayName);
            return new ValidationResult(errorMessage, new[] { validationContext.MemberName! });
        }

        return ValidationResult.Success;
    }
}
