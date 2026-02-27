using FluentValidation;

namespace StudentCourseManagementAPI.DTO.Validations
{
    public class UpdateStudentDtoValidator : AbstractValidator<UpdateStudentDto>
    {
        public UpdateStudentDtoValidator() 
        {
            RuleFor(x => x.FirstName)
                    .NotEmpty().WithMessage("First name is required.")
                    .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.")
                    .Matches(@"^[A-Za-z\s\-']+$").WithMessage("First name can only contain letters, spaces, hyphens, and apostrophes");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.")
                .Matches(@"^[A-Za-z\s\-']+$").WithMessage("Last name can only contain letters, spaces, hyphens, and apostrophes");

            RuleFor(x => x.MatricNo)
                .NotEmpty().WithMessage("Matric number is required.")
                .MaximumLength(20).WithMessage("Matric number cannot exceed 20 characters.")
                .Matches(@"^[A-Za-z0-9\-/]+$").WithMessage("Matric number can only contain letters, numbers, hyphens, and slashes");

            RuleFor(x => x.Email)
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage("Invalid email format.");

            RuleFor(x => x.PhoneNo)
                .MaximumLength(15).When(x => !string.IsNullOrEmpty(x.PhoneNo))
                .Matches(@"^\+?[0-9\s\-]+$").When(x => !string.IsNullOrEmpty(x.PhoneNo))
                .WithMessage("Phone number can only contain digits, spaces, hyphens, and an optional leading plus sign.");

            RuleFor(x => x.Gender)
                .Must(g => string.IsNullOrEmpty(g) || new[] { "Male", "Female", "Other" }.Contains(g))
                .WithMessage("Gender must be Male, Female, or Other");

            RuleFor(x => x.DateOfBirth)
                .Must(dob => dob < DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16)))
                .WithMessage("Student must be at least 16 years old");

            RuleFor(x => x.Faculty)
                .MaximumLength(100).
                When(x => !string.IsNullOrEmpty(x.Faculty));

            RuleFor(x => x.Department)
                .MaximumLength(100)
                .When(x => !string.IsNullOrEmpty(x.Department));

            RuleFor(x => x.Level)
                .InclusiveBetween(100, 600).WithMessage("Level must be between 100 and 600");
        }

    }
}
