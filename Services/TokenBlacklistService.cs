using Microsoft.Extensions.Caching.Memory;
using StudentCourseManagementAPI.Services.Interface;

namespace StudentCourseManagementAPI.Services
{
    public class TokenBlacklistService : ITokenBlacklistService
    {
        private readonly IMemoryCache _cache;

        public TokenBlacklistService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public void RevokeToken(string jti, DateTime expiresAt)
        {
            var ttl = expiresAt - DateTime.UtcNow;
            if (ttl <= TimeSpan.Zero) return;

            _cache.Set(
                key: $"blacklist:{jti}",
                value: true,
                absoluteExpiration: DateTimeOffset.UtcNow.Add(ttl)
            );
        }

        public bool IsRevoked(string jti)
            => _cache.TryGetValue($"blacklist:{jti}", out _);

    }
}
