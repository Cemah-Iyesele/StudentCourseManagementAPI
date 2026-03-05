using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagementAPI.DTO
{
    public class CreateCourseDto
    {
        [Required(ErrorMessage = "Course Title is required.")]
        [MaxLength(100, ErrorMessage = "Course Title cannot exceed 100 characters.")]
        public string CourseTitle { get; set; } = null!;

        [Required(ErrorMessage = "Course Description is required.")]
        [MaxLength(1000, ErrorMessage = "Course Description cannot exceed 1000 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Course Title can only contain letters and spaces.")]
        public string? CourseDescription { get; set; }

        [Required(ErrorMessage = "Course Code is required.")]
        [MaxLength(20, ErrorMessage = "Course Code cannot exceed 20 characters.")]
        [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Course Code can only contain letters and numbers.")]
        public string CourseCode { get; set; }

        [Required(ErrorMessage = "Credit Unit is required.")]
        [Range(1, 6, ErrorMessage = "Credit Unit must be between 1 and 6.")]
        public int CreditUnit { get; set; }

        [Required(ErrorMessage = "Level is required.")]
        [Range(100, 500, ErrorMessage = "Level must be between 100 and 700.")]
        public int Level { get; set; }

        [Required(ErrorMessage = "Semester is required.")]
        [Range(1, 2, ErrorMessage = "Semester must be either 1 or 2.")]
        public string Semester { get; set; }
    }

    public class UpdateCourseDto
    {
        [Required(ErrorMessage = "Course Title is required.")]
        [MaxLength(100, ErrorMessage = " Course Title cannot exceed 100 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Course Title can only contain letters and spaces.")]
        public string CourseTitle { get; set; }

        [Required(ErrorMessage = "Course Description is required.")]
        [MaxLength(1000, ErrorMessage = "Course Description cannot exceed 1000 characters.")]
        public string CourseDescription { get; set; }

        [Required(ErrorMessage = "Course Code is required.")]
        [MaxLength(20, ErrorMessage = "Course Code cannot exceed 20 characters.")]
        [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Course Code can only contain letters and numbers.")]
        public string CourseCode { get; set; }

        [Required(ErrorMessage = "Credit Unit is required.")]
        [Range(1, 6, ErrorMessage = "Credit Unit must be between 1 and 6.")]
        public int CreditUnit { get; set; }

        [Required(ErrorMessage = "Level is required.")]
        [Range(100, 500, ErrorMessage = "Level must be between 100 and 700.")]
        public int Level { get; set; }

        [Required(ErrorMessage = "Semester is required.")]
        [Range(1, 2, ErrorMessage = "Semester must be either 1 or 2.")]
        public string Semester { get; set; }
    }

    public class CourseDto
    {
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; }
        public string? CourseDescription { get; set; }
        public string CourseCode { get; set; }
        public int CreditUnit { get; set; }
        public int Level { get; set; }
        public string Semester { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }      
        public int EnrolledStudentCount { get; set; }
    }
}
