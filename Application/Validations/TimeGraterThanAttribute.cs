using System.ComponentModel.DataAnnotations;

namespace Application.Validations;

public class TimeGreaterThanAttribute : ValidationAttribute
{
    private readonly string _comparisonProperty;

    public TimeGreaterThanAttribute(string comparisonProperty)
    {
        _comparisonProperty = comparisonProperty;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var currentValue = (TimeSpan?)value;

        var property = validationContext.ObjectType.GetProperty(_comparisonProperty);
        if (property == null)
            return new ValidationResult($"Propiedad {_comparisonProperty} no encontrada");

        var comparisonValue = (TimeSpan?)property.GetValue(validationContext.ObjectInstance);

        if (currentValue <= comparisonValue)
            return new ValidationResult(ErrorMessage ?? $"Debe ser mayor que {_comparisonProperty}");

        return ValidationResult.Success;
    }
}