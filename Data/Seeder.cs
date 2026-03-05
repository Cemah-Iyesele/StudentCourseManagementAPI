using Microsoft.AspNetCore.Identity;
using StudentCourseManagementAPI.Model;

namespace StudentCourseManagementAPI.Data
{
    public static class Seeder
    {
        public static async Task SeedSuperAdmin(AppDbContext appDbContext, IConfiguration configuration)
        {
            if (!appDbContext.Users.Any(u => u.Role == "SuperAdmin"))
            {
                var hasher = new PasswordHasher<User>();
                var superAdmin = new User
                {
                    UserId = Guid.NewGuid(),
                    FirstName = configuration["SuperAdmin:FirstName"] ?? "Super",
                    LastName = configuration["SuperAdmin:LastName"] ?? "Admin",
                    Email = configuration["SuperAdmin:Email"] ?? "superadmin@school.com",
                    PhoneNo = "00000000000",
                    Role = "SuperAdmin",
                    RefreshToken = "",                           
                    RefreshTokenExpiry = DateTime.UtcNow.AddDays(30),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                superAdmin.PasswordHash = hasher.HashPassword(
                    superAdmin,
                    configuration["SuperAdmin:Password"] ?? "SuperAdmin@123"
                );
                
                appDbContext.Users.Add(superAdmin);
                await appDbContext.SaveChangesAsync();
            }
        }
    }
}
