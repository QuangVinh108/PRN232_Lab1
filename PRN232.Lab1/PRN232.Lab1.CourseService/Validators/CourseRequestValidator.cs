using FluentValidation;
using PRN232.Lab1.CourseService.RequestModels;

namespace PRN232.Lab1.CourseService.Validators
{
    public class CourseRequestValidator : AbstractValidator<CourseRequest>
    {
        public CourseRequestValidator()
        {
            RuleFor(x => x.CourseName)
                .NotEmpty().WithMessage("Course name is required")
                .MaximumLength(100).WithMessage("Course name cannot exceed 100 characters");

            RuleFor(x => x.SemesterId)
                .GreaterThan(0).WithMessage("Semester ID must be greater than 0");
        }
    }
}
