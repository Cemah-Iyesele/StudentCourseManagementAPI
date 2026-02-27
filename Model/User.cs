namespace StudentCourseManagementAPI.Model
{
    public class User
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string? Role { get; set; } 
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        //public Students Student { get; set; }
        public ICollection<Courses> Courses { get; set; } = new List<Courses>();
        public ICollection<StudentCourses> StudentCourses { get; set;} = new List<StudentCourses>();
    }
}

