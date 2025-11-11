using Microsoft.EntityFrameworkCore;
using dialastock.Models;
using dialastock.Services;

namespace dialastock.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var loginCodeGenerator = scope.ServiceProvider.GetRequiredService<ILoginCodeGenerator>();

            if (await context.Users.AnyAsync())
            {
                return;
            }

            var users = new List<User>
            {
                new User
                {
                    FullName = "Admin User",
                    ContactNumber = "0123456789",
                    Role = "Admin",
                    LoginCode = "ADM-217B528A",
                    Password = "admin123",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    FullName = "Dolly Molly",
                    ContactNumber = "0123456789",
                    Role = "Scanner",
                    LoginCode = "SCN-5B8B2D50",
                    Password = "scanner123",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    FullName = "Bill Jones",
                    ContactNumber = "0123456789",
                    Role = "Client",
                    LoginCode = "CLT-6EEC1984",
                    Password = "client123",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    FullName = "Risima Gala",
                    ContactNumber = "1234567890",
                    Role = "Manager",
                    LoginCode = "MGR-E5B64B28",
                    Password = "manager123",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    FullName = "Ayanda Mhlaba",
                    ContactNumber = "0123456789",
                    Role = "Manager",
                    LoginCode = "MGR-D8DAE91E",
                    Password = "manager123",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }
    }
}