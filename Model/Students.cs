using StudentCourseManagementAPI.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentCourseManagementAPI.Model
{
    public class Students
    {
        [Key]
        public Guid StudentId { get; set; }

        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        [Required, MaxLength(20)]
        public string MatricNo { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Faculty { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Department { get; set; } = null!;

        [Range(100, 600)]
        public int Level { get; set; }

        [Required, MaxLength(10)]
        public Gender Gender { get; set; } 

        [Required]
        public DateOnly DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<StudentCourses> StudentCourse { get; set; }
    }

    public enum Gender
    {
        Male,
        Female,
        Other
    }
}