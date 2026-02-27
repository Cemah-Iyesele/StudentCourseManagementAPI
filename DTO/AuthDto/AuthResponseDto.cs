namespace StudentCourseManagementAPI.DTO.AuthDto
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public string Message { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
