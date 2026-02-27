using FluentValidation;

namespace StudentCourseManagementAPI.DTO.Validations
{
    public class CreateCourseDtoValidator : AbstractValidator<CreateCourseDto>
    {
        public CreateCourseDtoValidator()
        {
            RuleFor(x => x.CourseTitle)
                .NotEmpty().WithMessage("Course title is required")
                .MaximumLength(150)
                .WithMessage("Course title cannot exceed 150 characters");

            RuleFor(x => x.CourseDescription)
                .MaximumLength(600)
                .WithMessage("Course description is required")
                .When(x => !string.IsNullOrEmpty(x.CourseDescription));

            RuleFor(x => x.CourseCode)
                .MaximumLength(15).When(x => !string.IsNullOrEmpty(x.CourseCode))
                .Matches(@"^\+?[0-9\s\-]+$").When(x => !string.IsNullOrEmpty(x.CourseCode))
                .WithMessage("Phone number can only contain digits, spaces, hyphens, and an optional leading plus sign.");

            RuleFor(x => x.CreditUnit)
                .GreaterThan(0).WithMessage("Credit units must be greater than 0")
                .LessThanOrEqualTo(10).WithMessage("Credit units cannot exceed 10");

            RuleFor(x => x.Level)
              .InclusiveBetween(100, 700)
              .WithMessage("Level must be between 100 and 700.");

            RuleFor(x => x.Semester)
              .NotEmpty().WithMessage("Semester is required.")
              .Must(s => new[] { "First", "Second" }.Contains(s))
              .WithMessage("Semester must be either First or Second.");
        }
    }
}
