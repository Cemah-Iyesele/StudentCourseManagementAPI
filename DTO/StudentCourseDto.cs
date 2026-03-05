using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagementAPI.DTO
{
    public class StudentCourseDto
    {
        [Required]
        public Guid CourseId { get; set; }

        [Required]
        [MaxLength(20)]
        [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Course Code can only contain letters and numbers.")]
        public string CourseCode { get; set; }

        [Required]
        [MaxLength(50)]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Course Title can only contain letters and spaces.")]
        public string CourseTitle { get; set; }

        [Required]
        [Range(1, 6, ErrorMessage = "Credit Unit must be between 1 and 6.")]
        public int CreditUnit { get; set; }

        [Required]
        [Range(100, 600, ErrorMessage = "Level must be between 100 and 600.")]
        public int Level { get; set; }

        [Required]
        [RegularExpression(@"^[1-2]$", ErrorMessage = "Semester must be either 1 or 2.")]
        public string Semester { get; set; }
        public DateTime EnrolledAt { get; set; }
    }

    public class AssignCourseDto
    {
        [Required(ErrorMessage = "Student ID is required.")]
        public Guid StudentId { get; set; }

        [Required(ErrorMessage = "Course ID is required.")]
        public Guid CourseId { get; set; }
    }
}
