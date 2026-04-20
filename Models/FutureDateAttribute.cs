using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

public class FutureDateAttribute : ValidationAttribute, IClientModelValidator
{
    private int _years;

    public FutureDateAttribute(int years)
    {
        _years = years;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value == null)
            return ValidationResult.Success;

        DateTime date = (DateTime)value;

        if (date.Date <= DateTime.Today)
            return new ValidationResult("Date must be in the future");

        if (date.Date > DateTime.Today.AddYears(_years))
            return new ValidationResult($"Date cannot be more than {_years} years ahead");

        return ValidationResult.Success;
    }

   
    public void AddValidation(ClientModelValidationContext context)
    {
        if (!context.Attributes.ContainsKey("data-val"))
            context.Attributes.Add("data-val", "true");

        context.Attributes.Add("data-val-futuredate-years", _years.ToString());

        context.Attributes.Add("data-val-futuredate",
            base.ErrorMessage ??
            $"Date must be in the future and within {_years} years");
    }
}
