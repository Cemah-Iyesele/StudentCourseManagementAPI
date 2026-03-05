using Microsoft.AspNetCore.Mvc;
using StudentCourseManagementAPI.Data;
using StudentCourseManagementAPI.DTO.AuthDto;
using StudentCourseManagementAPI.Model;
using StudentCourseManagementAPI.Services.Interface;
using System.Net;

namespace StudentCourseManagementAPI.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : Controller
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IAuthService _authService;
        private readonly AppDbContext _appDbContext;

        public AuthController(ILogger<AuthController> logger, IConfiguration config, IAuthService authService, AppDbContext appDbContext)
        {
            _logger = logger;
            _configuration = config;
            _authService = authService;
            _appDbContext = appDbContext;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ServiceResponse<LoginResponseDto>
                {
                    Data = null,
                    Message = "Invalid input data",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }

            try
            {
                var serviceResponse = await _authService.LoginAsync(loginDto);

                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<LoginResponseDto>
                    {
                        Data = null,
                        Message = "Invalid email or password.",
                        StatusCode = (int)HttpStatusCode.Unauthorized,
                        IsSuccess = false
                    });
                }

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging in");

                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ServiceResponse<LoginResponseDto>
                    {
                        Data = null,
                        Message = "An error occurred during login.",
                        StatusCode = (int)HttpStatusCode.InternalServerError,
                        IsSuccess = false
                    });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ServiceResponse<RegisterDto>
                {
                    Data = null,
                    Message = "Invalid input data",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }

            try
            {
                var serviceResponse = await _authService.RegisterAsync(registerDto);

                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<RegisterDto>
                    {
                        Data = null,
                        Message = serviceResponse.Message,
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration failed");

                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ServiceResponse<RegisterDto>
                    {
                        Data = null,
                        Message = "An error occurred during registration.",
                        StatusCode = (int)HttpStatusCode.InternalServerError,
                        IsSuccess = false
                    });
            }
        }

        [HttpPut("updateprofile/{userId}")]
        public async Task<IActionResult> UpdateProfile(Guid userId, [FromBody] UpdateProfileDto updateProfileDto)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ServiceResponse<UpdateProfileDto>
                {
                    Data = null,
                    Message = "Invalid input data",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }

            try
            {
                var serviceResponse = await _authService.UpdateUserAsync(userId, updateProfileDto);

                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<UpdateProfileDto>
                    {
                        Data = null,
                        Message = "User not found.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile");

                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ServiceResponse<UpdateProfileDto>
                    {
                        Data = null,
                        Message = "An error occurred while updating the profile.",
                        StatusCode = (int)HttpStatusCode.InternalServerError,
                        IsSuccess = false
                    });
            }
        }

        [HttpPost("refreshtoken")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto refreshTokenDto)
        {
            try
            {
                var serviceResponse = await _authService.RefreshTokenAsync(refreshTokenDto);

                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<RefreshTokenResponseDto>
                    {
                        Data = null,
                        Message = "Invalid or expired refresh token.",
                        StatusCode = (int)HttpStatusCode.Unauthorized,
                        IsSuccess = false
                    });
                }

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing token");

                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ServiceResponse<RefreshTokenResponseDto>
                    {
                        Data = null,
                        Message = "An error occurred while refreshing the token.",
                        StatusCode = (int)HttpStatusCode.InternalServerError,
                        IsSuccess = false
                    });
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutDto logoutDto)
        {
            try
            {
                var serviceResponse = await _authService.LogoutAsync(logoutDto);

                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<LogoutDto>
                    {
                        Data = null,
                        Message = "Logout failed.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");

                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ServiceResponse<LogoutDto>
                    {
                        Data = null,
                        Message = "An error occurred during logout.",
                        StatusCode = (int)HttpStatusCode.InternalServerError,
                        IsSuccess = false
                    }
                );
            }
        }
    }
}