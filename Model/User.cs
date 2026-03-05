using StudentCourseManagementAPI.Model;
using System.ComponentModel.DataAnnotations;

public class User
{
    public Guid UserId { get; set; }

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = null!;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = null!;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = null!;

    [Phone, MaxLength(20)]
    public string PhoneNo { get; set; }

    public string? MatricNo { get; set; }
    public string? StaffNo { get; set; }

    [MaxLength(255)]
    public string PasswordHash { get; set; } = null!;

    [Required]
    public string Role { get; set; } 

    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }

    public ICollection<Courses> Courses { get; set; } 
    public ICollection<StudentCourses> StudentCourses { get; set; } 
}