using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentCourseManagementAPI.Data;
using StudentCourseManagementAPI.DTO.AuthDto;
using StudentCourseManagementAPI.Model;
using StudentCourseManagementAPI.Services.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace StudentCourseManagementAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _appDbContext;
        private readonly ILogger<AuthService> _logger;
        private readonly IConfiguration _configuration;

        public AuthService(AppDbContext appDbContext, ILogger<AuthService> logger, IConfiguration config)
        {
            _appDbContext = appDbContext;
            _logger = logger;
            _configuration = config;
        }

        public async Task<ServiceResponse<LoginResponseDto>> LoginAsync(LoginDto loginDto)
        {
            var serviceResponse = new ServiceResponse<LoginResponseDto>();

            try
            {
                var user = await _appDbContext.Users
                       .FirstOrDefaultAsync(x => x.Email == loginDto.Email);

                if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                {
                    serviceResponse.Message = "Invalid email or password.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.Unauthorized;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var accessToken = GenerateJwtToken(user);

                var refreshToken = GenerateRefreshToken();
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
                await _appDbContext.SaveChangesAsync();

                var loginResponse = new LoginResponseDto
                {
                    Token = accessToken,
                    RefreshToken = refreshToken,
                    Message = "Login successful",
                    ExpiresAt = DateTime.Now.AddMinutes(
                        int.TryParse(_configuration["Jwt:TokenExpirationInMinutes"], out int expiry)? expiry : 15),
                    Role = user.Role ?? "Student",
                };

                serviceResponse.Data = loginResponse;
                serviceResponse.Message = "Login successful";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logining in.");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<RegisterDto>> RegisterAsync(RegisterDto registerDto)
        {
            var response = new ServiceResponse<RegisterDto>();

            try
            {
                if (registerDto.Password != registerDto.ConfirmPassword)
                {
                    response.Message = "Passwords do not match.";
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response.IsSuccess = false;
                    return response;
                }

                var isUserExist = await _appDbContext.Users.FirstOrDefaultAsync(u => u.Email == registerDto.Email);
                if (isUserExist != null)
                {
                    response.Message = "Email already registered.";
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response.IsSuccess = false;
                    return response;
                }

                var user = new User
                {
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    PhoneNo = registerDto.PhoneNo,
                    Email = registerDto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                    Role = registerDto.Role,
                   };

                await _appDbContext.Users.AddAsync(user);
                await _appDbContext.SaveChangesAsync();

                response.Message = "User registered successfully. Please log in.";
                response.StatusCode = (int)HttpStatusCode.Created;
                response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration failed!");
                response.Message = "Internal Server Error.";
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                response.IsSuccess = false;
            }

            return response;
        }

        public async Task<ServiceResponse<RefreshTokenResponseDto>> RefreshTokenAsync(RefreshTokenDto refreshDto)
        {
            var servoceResponse = new ServiceResponse<RefreshTokenResponseDto>();

            try
            {
                 var user = await _appDbContext.Users
                            .FirstOrDefaultAsync(u => u.RefreshToken == refreshDto.RefreshToken &&
                                                 u.RefreshTokenExpiry > DateTime.UtcNow);

                if (user == null)
                {
                    servoceResponse.Message = "Invalid or expired refresh token.";
                    servoceResponse.StatusCode = (int)HttpStatusCode.Unauthorized;
                    servoceResponse.IsSuccess = false;
                    return servoceResponse;
                }

                var newAccessToken = GenerateJwtToken(user);

                var newRefreshToken = GenerateRefreshToken();
                user.RefreshToken = newRefreshToken;
                user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
                await _appDbContext.SaveChangesAsync();

                var refreshResponse = new RefreshTokenResponseDto
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(60)
                };

                servoceResponse.Data = refreshResponse;
                servoceResponse.Message = "Token refreshed successfully.";
                servoceResponse.StatusCode = (int)HttpStatusCode.OK;
                servoceResponse.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Refresh token failed");
                servoceResponse.Message = "Internal Server Error.";
                servoceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                servoceResponse.IsSuccess = false;
            }

            return servoceResponse;
        }

        public async Task<ServiceResponse<LogoutDto>> LogoutAsync(LogoutDto logoutDto)
        {
            var serviceResponse = new ServiceResponse<LogoutDto>();

            try
            {
                var user = await _appDbContext.Users.FirstOrDefaultAsync(u => u.RefreshToken == logoutDto.RefreshToken);

                if (user != null)
                {
                    user.RefreshToken = null;
                    await _appDbContext.SaveChangesAsync();
                }

                serviceResponse.Message = "Logged out successfully.";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout failed");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role ?? "Student")
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(
                    int.TryParse(_configuration["Jwt:TokenExpirationInMinutes"], out int expiry) ? expiry : 15),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

    }
}

