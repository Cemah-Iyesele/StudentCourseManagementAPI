namespace StudentCourseManagementAPI.DTO.AuthDto
{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; }
        public string Message { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; } = DateTime.UtcNow;
        public string Role { get; set; }
        public Guid? StudentId { get; set; }
        public string? MatricNo { get; set; }
    }
}
