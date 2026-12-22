using System.ComponentModel.DataAnnotations;
using RecipeBox_CEV_BA.Helpers;

namespace RecipeBox_CEV_BA.Validation;

public class IngredientsListAttribute : ValidationAttribute
{
    public IngredientsListAttribute() 
    {
        ErrorMessage = "Adauga cel putin un ingredient";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string text || string.IsNullOrWhiteSpace(text))
        {
            return ValidationResult.Success;
        }

        if (IngredientsHelper.Split(text).Count > 0)
        {
            return ValidationResult.Success;
        }

        var memberNames = validationContext.MemberName is null ? null : new[] { validationContext.MemberName };

        return new ValidationResult(ErrorMessage, memberNames) ;
    }
}