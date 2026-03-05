using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentCourseManagementAPI.Data;
using StudentCourseManagementAPI.DTO.AuthDto;
using StudentCourseManagementAPI.Model;
using StudentCourseManagementAPI.Profiles;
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
        private readonly ITokenBlacklistService _tokenBlacklist;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(AppDbContext appDbContext, ILogger<AuthService> logger, IConfiguration config, ITokenBlacklistService tokenBlacklist, IPasswordHasher<User> passwordHasher)
        {
            _appDbContext = appDbContext;
            _logger = logger;
            _configuration = config;
            _tokenBlacklist = tokenBlacklist;
            _passwordHasher = passwordHasher;
        }

        public async Task<ServiceResponse<LoginResponseDto>> LoginAsync(LoginDto loginDto)
        {
            var serviceResponse = new ServiceResponse<LoginResponseDto>();

            try
            {
                var user = await _appDbContext.Users
                       .FirstOrDefaultAsync(x => x.Email == loginDto.Email);

                if (user == null)
                {
                    serviceResponse.Message = "Invalid email or password.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.Unauthorized;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);
               
                if (result == PasswordVerificationResult.Failed)
                {
                    serviceResponse.Message = "Invalid email or password.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.Unauthorized;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var (accessToken, jti, expiresAt) = GenerateJwtToken(user);

                var refreshToken = GenerateRefreshToken();
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
                await _appDbContext.SaveChangesAsync();

                var loginResponse = new LoginResponseDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    Message = "Login successful",
                    ExpiresAt = expiresAt,
                    Role = user.Role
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

        public async Task<ServiceResponse<RegisterResponseDto>> RegisterAsync(RegisterDto registerDto)
        {
            var serviceResponse = new ServiceResponse<RegisterResponseDto>();

            try
            {
                if (registerDto.Password != registerDto.ConfirmPassword)
                {
                    serviceResponse.Message = "Passwords do not match.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var isUserExist = await _appDbContext.Users
                                                     .FirstOrDefaultAsync(u => u.Email == registerDto.Email);
                if (isUserExist != null)
                {
                    serviceResponse.Message = "Email already registered.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var user = UserMapper.ToEntity(registerDto);

                user.PasswordHash = _passwordHasher.HashPassword(user, registerDto.Password);

                await _appDbContext.Users.AddAsync(user);
                await _appDbContext.SaveChangesAsync();

                var registerResponse = UserMapper.ToRegisterResponse(user);

                serviceResponse.Data = registerResponse;
                serviceResponse.Message = "User registered successfully. Please log in.";
                serviceResponse.StatusCode = (int)HttpStatusCode.Created;
                serviceResponse.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration failed!");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }

            return serviceResponse;
        }

        public async Task<ServiceResponse<UpdateProfileDto>> UpdateUserAsync(Guid userId, UpdateProfileDto updateProfileDto)
        {
            var serviceResponse = new ServiceResponse<UpdateProfileDto>();

            try
            {
                var user = await _appDbContext.Users
                            .FirstOrDefaultAsync(u => u.UserId ==userId);

                if (user == null)
                {
                    serviceResponse.Message = "User not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.NotFound;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;

                }

                UserMapper.UpdateEntity(user, updateProfileDto);

                await _appDbContext.SaveChangesAsync();

                serviceResponse.Data = updateProfileDto;
                serviceResponse.Message = "Profile updated successfully.";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile.");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int) HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }

            return serviceResponse;
        }

        public async Task<ServiceResponse<RefreshTokenResponseDto>> RefreshTokenAsync(RefreshTokenDto refreshDto)
        {
            var serviceResponse = new ServiceResponse<RefreshTokenResponseDto>();

            try
            {
                 var user = await _appDbContext.Users
                            .FirstOrDefaultAsync(u => u.RefreshToken == refreshDto.RefreshToken &&
                                                 u.RefreshTokenExpiry >= DateTime.UtcNow);

                if (user == null)
                {
                    serviceResponse.Message = "Invalid or expired refresh token.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.Unauthorized;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var (newAccessToken, _, expiresAt) = GenerateJwtToken(user);

                var newRefreshToken = GenerateRefreshToken();
                user.RefreshToken = newRefreshToken;
                user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
                await _appDbContext.SaveChangesAsync();

                var refreshResponse = new RefreshTokenResponseDto
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(15)
                };

                serviceResponse.Data = refreshResponse;
                serviceResponse.Message = "Token refreshed successfully.";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Refresh token failed");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }

            return serviceResponse;
        }

        public async Task<ServiceResponse<LogoutDto>> LogoutAsync(LogoutDto logoutDto)
        {
            var serviceResponse = new ServiceResponse<LogoutDto>();

            try
            {
                //blacklisting token so it can't be used anymore after refresh or logout
                if (!string.IsNullOrEmpty(logoutDto.AccessToken))
                {
                    var handler = new JwtSecurityTokenHandler();

                    if (handler.CanReadToken(logoutDto.AccessToken))
                    {
                        var jwt = handler.ReadJwtToken(logoutDto.AccessToken);
                        var jti = jwt.Id;
                        var expiresAt = jwt.ValidTo;

                        if (!string.IsNullOrEmpty(jti))
                        {
                            _tokenBlacklist.RevokeToken(jti, expiresAt);
                            _logger.LogInformation("Access token {Jti} blacklisted on logout.", jti);
                        }
                    }
                }

                var user = await _appDbContext.Users
                                 .FirstOrDefaultAsync(u => u.RefreshToken == logoutDto.RefreshToken);

                if (user != null)
                {
                    user.RefreshToken = null;
                    user.RefreshTokenExpiry = null;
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

        private (string token, string jti, DateTime expiresAt) GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var jti = Guid.NewGuid().ToString(); 

            var expiresAt = DateTime.UtcNow.AddMinutes(
                int.TryParse(_configuration["Jwt:TokenExpirationInMinutes"], out int expiry) ? expiry : 15);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Jti, jti),  
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role ?? "Student")
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds);

            return (new JwtSecurityTokenHandler().WriteToken(token), jti, expiresAt);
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

