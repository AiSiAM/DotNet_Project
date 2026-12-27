using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.ValidationAttributes;

[AttributeUsage(AttributeTargets.Property)]
public class DateNotEarlierThanAttribute : ValidationAttribute
{
    private readonly string _comparisonProperty;

    public DateNotEarlierThanAttribute(string comparisonProperty)
    {
        _comparisonProperty = comparisonProperty;
    }

    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success;

        var property = validationContext.ObjectType
            .GetProperty(_comparisonProperty);

        if (property is null)
        {
            return new ValidationResult(
                $"Property {_comparisonProperty} was not found.");
        }

        var comparisonValue = property.GetValue(
            validationContext.ObjectInstance);

        if (comparisonValue is null)
            return ValidationResult.Success;

        if (value is not DateTime currentDate ||
            comparisonValue is not DateTime comparisonDate)
        {
            return new ValidationResult(
                "Date validation requires DateTime properties.");
        }

        if (currentDate < comparisonDate)
        {
            return new ValidationResult(
                ErrorMessage ??
                $"{validationContext.DisplayName} cannot be earlier than {_comparisonProperty}.");
        }

        return ValidationResult.Success;
    }
}