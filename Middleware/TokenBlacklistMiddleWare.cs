using StudentCourseManagementAPI.Services.Interface;
using System.IdentityModel.Tokens.Jwt;

namespace StudentCourseManagementAPI.Middleware
{
    public class TokenBlacklistMiddleWare
    {
        private readonly RequestDelegate _next;

        public TokenBlacklistMiddleWare(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ITokenBlacklistService blacklist)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

            if (authHeader != null && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                var token = authHeader["Bearer ".Length..].Trim();

                var handler = new JwtSecurityTokenHandler();
                if (handler.CanReadToken(token))
                {
                    var jwt = handler.ReadJwtToken(token);
                    var jti = jwt.Id;

                    if (!string.IsNullOrEmpty(jti) && blacklist.IsRevoked(jti))
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        await context.Response.WriteAsync(
                            """{"isSuccess":false,"statusCode":401,"message":"Token has been revoked. Please log in again."}"""
                        );
                        return; 
                    }
                }
            }

            await _next(context);
        }
    }
}
