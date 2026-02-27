namespace StudentCourseManagementAPI.DTO.AuthDto
{
    public class RegisterDto
    {
        public string FirstName { get; set; } 
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string Role { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class RefreshTokenDto
    {
        public string RefreshToken { get; set; }
    }

    public class RefreshTokenResponseDto
    {
        public string AccessToken { get; set; } 
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
