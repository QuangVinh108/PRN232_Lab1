using FluentValidation;
using PRN232.Lab1.StudentService.RequestModels;
using System;

namespace PRN232.Lab1.StudentService.Validators
{
    public class StudentRequestValidator : AbstractValidator<StudentRequest>
    {
        public StudentRequestValidator()
        {
            RuleFor(x => x.StudentCode)
                .NotEmpty().WithMessage("Student Code is required")
                .Matches(@"^[A-Z]{2}\d{5}$").WithMessage("Student Code must follow FPTU style format (e.g., SE19886, CE18793)");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full Name is required")
                .MaximumLength(100).WithMessage("Full Name cannot exceed 100 characters");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid Email Address format")
                .MaximumLength(100).WithMessage("Email cannot exceed 100 characters");

            RuleFor(x => x.DateOfBirth)
                .NotNull().WithMessage("Date of Birth is required")
                .LessThan(DateTime.UtcNow).WithMessage("Date of Birth must be in the past");
        }
    }
}
