namespace StudentCourseManagementAPI.Services.Interface
{
    public interface ITokenBlacklistService
    {
        void RevokeToken(string jti, DateTime expiresAt);
        bool IsRevoked(string jti);
    }
}
