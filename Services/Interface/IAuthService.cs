using StudentCourseManagementAPI.DTO.AuthDto;
using StudentCourseManagementAPI.Model;

namespace StudentCourseManagementAPI.Services.Interface
{
    public interface IAuthService
    {
        Task<ServiceResponse<LoginResponseDto>> LoginAsync(LoginDto loginDto);
        Task<ServiceResponse<RegisterDto>> RegisterAsync(RegisterDto registerDto);
        Task<ServiceResponse<RefreshTokenResponseDto>> RefreshTokenAsync(RefreshTokenDto refreshDto);
        Task<ServiceResponse<LogoutDto>> LogoutAsync(LogoutDto logoutDto);
    }
}
