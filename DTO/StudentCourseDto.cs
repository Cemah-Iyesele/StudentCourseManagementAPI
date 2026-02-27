namespace StudentCourseManagementAPI.DTO
{
    public class StudentCourseDto
    {
        public Guid CourseId { get; set; }
        public string CourseCode { get; set; } 
        public string CourseTitle { get; set; } 
        public int CreditUnit { get; set; }
        public string Level { get; set; }
        public string Semester { get; set; } 
        public DateTime EnrolledAt { get; set; }
    }

    public class AssignCourseDto
    {
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
    }
}
