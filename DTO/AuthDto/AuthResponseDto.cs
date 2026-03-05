namespace StudentCourseManagementAPI.DTO.AuthDto
{
    public class AuthResponseDto
    {
        public string AccessToken { get; set; }
        public string Message { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
