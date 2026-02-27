using Microsoft.AspNetCore.Mvc;
using StudentCourseManagementAPI.Data;
using StudentCourseManagementAPI.DTO.AuthDto;
using StudentCourseManagementAPI.Model;
using StudentCourseManagementAPI.Services;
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
                return BadRequest(new ServiceResponse<LoginDto>
                {
                    Data = null,
                    Message = "Invalid input data",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }

            var serviceResponse = await _authService.LoginAsync(loginDto);

            if (!serviceResponse.IsSuccess)
            {
                return Unauthorized(serviceResponse);
            }

            return Ok(serviceResponse);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ServiceResponse<RegisterDto>
                {
                    Data = null,
                    Message = "Invalid input data",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }
             
            var serviceResponse = await _authService.RegisterAsync(registerDto);

                if (!serviceResponse.IsSuccess)
                {
                    return BadRequest(serviceResponse);
                }

            return Created("", serviceResponse);
        }

        [HttpPost("refreshtoken")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto refreshTokenDto)
        {
            var serviceResponse = await _authService.RefreshTokenAsync(refreshTokenDto);
           
            if (!serviceResponse.IsSuccess)
            {
                return Unauthorized(serviceResponse);
            }
            return Ok(serviceResponse);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> LogOut([FromBody] LogoutDto logoutDto)
        {
            var serviceResponse = await _authService.LogoutAsync(logoutDto);

            if(serviceResponse.IsSuccess)
            {
                return Ok(serviceResponse); 
            }
            return BadRequest(serviceResponse); 
        }
    }
}
