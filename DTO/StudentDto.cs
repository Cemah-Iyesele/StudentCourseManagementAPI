using StudentCourseManagementAPI.Model;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StudentCourseManagementAPI.DTO
{
    public class StudentDto
    {
        public Guid StudentId { get; set; }
        public Guid UserId { get; set; }

        public string MatricNo { get; set; }
        public string Faculty { get; set; }
        public string Department { get; set; }
        public int Level { get; set; }

        public string Email { get; set; }
        public string PhoneNo { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Gender Gender { get; set; }
        public DateOnly? DateOfBirth { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<StudentCourseDto> EnrolledCourses { get; set; } = new();
    }

    public class CreateStudentDto
    {
        [Required(ErrorMessage = "UserId is required.")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Matric number is required.")]
        [StringLength(15, MinimumLength = 6, ErrorMessage = "Matric number must be 6–15 characters.")]
        public string MatricNo { get; set; } = null!;

        [Required(ErrorMessage = "Faculty is required.")]
        [MaxLength(100)]
        public string Faculty { get; set; } = null!;

        [Required(ErrorMessage = "Department is required.")]
        [MaxLength(100)]
        public string Department { get; set; } = null!;

        [Required(ErrorMessage = "Level is required.")]
        [Range(100, 600, ErrorMessage = "Level must be between 100 and 600.")]
        public int Level { get; set; }

        [Required(ErrorMessage = "Date of birth is required.")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Gender Gender { get; set; }
    }

    public class UpdateStudentDto
    {
        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Gender Gender { get; set; }

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        [StringLength(15, MinimumLength = 6)]
        public string MatricNo { get; set; }

        [Required]
        [MaxLength(100)]
        public string Faculty { get; set; }

        [Required]
        [MaxLength(100)]
        public string Department { get; set; }

        [Required]
        [Range(100, 600)]
        public int Level { get; set; }
    }
}
