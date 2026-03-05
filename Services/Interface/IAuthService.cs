using StudentCourseManagementAPI.DTO.AuthDto;
using StudentCourseManagementAPI.Model;

namespace StudentCourseManagementAPI.Services.Interface
{
    public interface IAuthService
    {
        Task<ServiceResponse<LoginResponseDto>> LoginAsync(LoginDto loginDto);
        Task<ServiceResponse<RegisterResponseDto>> RegisterAsync(RegisterDto registerDto);
        Task<ServiceResponse<UpdateProfileDto>> UpdateUserAsync(Guid userId, UpdateProfileDto updateProfileDto);
        Task<ServiceResponse<RefreshTokenResponseDto>> RefreshTokenAsync(RefreshTokenDto refreshDto);
        Task<ServiceResponse<LogoutDto>> LogoutAsync(LogoutDto logoutDto);
    }
}
