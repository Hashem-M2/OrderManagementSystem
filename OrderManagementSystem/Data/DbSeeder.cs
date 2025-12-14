using OrderManagementSystem.Models.Enums;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAdminAsync(OrderManagementDbContext context)
        {
            if (!context.Users.Any(u => u.Role == UserRole.Admin))
            {
                var admin = new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    Role = UserRole.Admin
                };

                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }
        }
    }

}
