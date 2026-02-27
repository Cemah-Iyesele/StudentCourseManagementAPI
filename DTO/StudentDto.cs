using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagementAPI.DTO
{
    public class StudentDto
    {
        public Guid StudentId { get; set; }
        [Required(ErrorMessage = "FirstName is well.")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "LastName is required.")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Matric Number is reqired.")]
        public string MatricNo { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Faculty { get; set; }
        [Required]
        public string Department { get; set; }
        public int Level { get; set; }
    }

    public class CreateStudentDto
    {
        [Required(ErrorMessage = "FirstName is required.")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "LastName is required.")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Matric Number is required.")]
        public string MatricNo { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Faculty { get; set; }
        [Required]
        public string Department { get; set; }
        public int Level { get; set; }
        //public Guid UserId { get; set; }
    }

    public class UpdateStudentDto
    {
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
        public Guid UserId { get; set; }
    }

}
