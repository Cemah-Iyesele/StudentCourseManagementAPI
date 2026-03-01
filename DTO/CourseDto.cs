using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagementAPI.DTO
{
    public class CourseDto
    {
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; }
        public string CourseDescription { get; set; }
        public string CourseCode { get; set; }
        public int CreditUnit { get; set; }
        public int Level { get; set; }
        public string Semester { get; set; }
    }


    public class CreateCourseDto
    {
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; }
        public string CourseDescription { get; set; }
        public string CourseCode { get; set; }
        public int CreditUnit { get; set; }
        public int Level { get; set; }
        public string Semester { get; set; }
    }
    public class UpdateCourseDto
    {
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; }
        public string CourseDescription { get; set; }
        public string CourseCode { get; set; }
        public int CreditUnit { get; set; }
        public int Level { get; set; }
        public string Semester { get; set; }
    }
}
