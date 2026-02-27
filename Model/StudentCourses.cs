namespace StudentCourseManagementAPI.Model
{
    public class StudentCourses
    {
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public Students Student { get; set; } 
        public Courses Course { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        public Guid? AssignedByUserId { get; set; }
        public User AssignedBy { get; set; }
    }
}
