using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PRN232.Lab1.API.Validators
{
    public class FptuStudentCodeAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value == null)
            {
                return ValidationResult.Success; // Let [Required] handle null values
            }

            if (value is string studentCode)
            {
                // Format: 2 uppercase letters followed by 5 digits (e.g. SE19886, CE18793)
                if (Regex.IsMatch(studentCode, @"^[A-Z]{2}\d{5}$"))
                {
                    return ValidationResult.Success;
                }
            }

            return new ValidationResult(ErrorMessage ?? "Student code must follow FPTU style format (e.g., SE19886, CE18793).");
        }
    }
}
