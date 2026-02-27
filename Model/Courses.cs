using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagementAPI.Model
{
    public class Courses
    {
        [Key]
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; }
        public string CourseDescription { get; set; }
        public string CourseCode { get; set; }
        public int CreditUnit { get; set; }
        public int Level { get; set; }
        public string Semester { get; set; }    
        public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
        public DateTime UpdatedAt { get; set;}= DateTime.UtcNow;
        public Guid? CreatedByUserId { get; set; }
        public User CreatedBy { get; set; }
        public ICollection<StudentCourses> StudentCourse { get; set; } = new List<StudentCourses>();
    }
}
