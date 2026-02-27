using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagementAPI.Model
{
    public class Students
    {
        [Key]
        public Guid StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MatricNo { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Faculty { get; set; }
        public string Department { get; set; }
        public int Level { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        //public Guid UserId { get; set; }
        //public User User { get; set; }
        public ICollection<StudentCourses> StudentCourse { get; set; } = new List<StudentCourses>();
    }
}
