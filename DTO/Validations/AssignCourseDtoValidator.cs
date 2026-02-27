using FluentValidation;

namespace StudentCourseManagementAPI.DTO.Validations
{
    public class AssignCourseDtoValidator : AbstractValidator<AssignCourseDto>
    {
        public AssignCourseDtoValidator() 
        {
            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage("StudentId is required.")
                .Must(id => id != Guid.Empty).WithMessage("StudentId must be a valid GUID.");

            RuleFor(x => x.CourseId)
                .NotEmpty().WithMessage("CourseId is required.")
                .Must(id => id != Guid.Empty).WithMessage("CourseId must be a valid GUID.");
        }
    }
}
