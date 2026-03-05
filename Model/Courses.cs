using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentCourseManagementAPI.Model
{
    public class Courses
    {
        [Key]
        public Guid CourseId { get; set; }

        [Required, MaxLength(150)]
        public string CourseTitle { get; set; } = null!;

        [MaxLength(1000)]
        public string? CourseDescription { get; set; }

        [Required, MaxLength(20)]
        public string CourseCode { get; set; } = null!;

        [Range(1, 6)]
        public int CreditUnit { get; set; }

        [Range(100, 500)]
        public int Level { get; set; }

        [Range(1, 2)]
        public string Semester { get; set; } = null!;   
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }       

        [ForeignKey(nameof(CreatedBy))]
        public Guid? CreatedByUserId { get; set; }
        public User? CreatedBy { get; set; }

        public ICollection<StudentCourses> StudentCourse { get; set; }
    }
}
