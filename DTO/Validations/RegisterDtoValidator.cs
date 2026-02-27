using FluentValidation;
using StudentCourseManagementAPI.DTO.AuthDto;

namespace StudentCourseManagementAPI.DTO.Validations
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.")
                .Matches(@"^[A-Za-z\s\-']+$").WithMessage("First name can only contain letters, spaces, hyphens, and apostrophes");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.")
                .Matches(@"^[A-Za-z\s\-']+$").WithMessage("Last name can only contain letters, spaces, hyphens, and apostrophes");

            RuleFor(x => x.Email)
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage("Invalid email format.");

            RuleFor(x => x.PhoneNo)
                .MaximumLength(15).When(x => !string.IsNullOrEmpty(x.PhoneNo))
                .Matches(@"^\+?[0-9\s\-]+$").When(x => !string.IsNullOrEmpty(x.PhoneNo))
                .WithMessage("Phone number can only contain digits, spaces, hyphens, and an optional leading plus sign.");

            RuleFor(x => x.Role)
                .Must(r => string.IsNullOrEmpty(r) || new[] { "Admin", "Student", "Lecturer" }.Contains(r))
                .WithMessage("Role must be Admin, Student, or Lecturer.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters")
                .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter")
                .Matches(@"[A-Z]").WithMessage("Passwoed must contain at least one uppercase letter")
                .Matches(@"[0-9]").WithMessage("Password must contain at least one number")
                .Matches(@"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]").WithMessage("Password must contain at least one special character.");

            RuleFor(x => x.ConfirmPassword)
               .NotEmpty().WithMessage("Confirm password is required")
               .Equal(x => x.Password).WithMessage("Passwords do not match");
        }
    }
}
