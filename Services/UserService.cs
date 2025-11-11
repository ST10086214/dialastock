using Microsoft.EntityFrameworkCore;
using dialastock.Models;
using dialastock.Data;

namespace dialastock.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILoginCodeGenerator _loginCodeGenerator;

        public UserService(ApplicationDbContext context, ILoginCodeGenerator loginCodeGenerator)
        {
            _context = context;
            _loginCodeGenerator = loginCodeGenerator;
        }

        public async Task<User?> AuthenticateAsync(string loginCode, string password)
        {
            try
            {
                // Use AsNoTracking for read operations - faster
                var user = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.LoginCode == loginCode && u.IsActive);

                if (user == null)
                    return null;

                // Simple password comparison (no hashing for speed)
                if (user.Password != password)
                    return null;

                // Update last login without tracking the entity
                await _context.Users
                    .Where(u => u.Id == user.Id)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(u => u.LastLoginAt, DateTime.UtcNow));

                return user;
            }
            catch
            {
                // Log error but don't expose details to user
                throw new Exception("Authentication failed");
            }
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> UserExistsAsync(string loginCode)
        {
            return await _context.Users
                .AsNoTracking()
                .AnyAsync(u => u.LoginCode == loginCode);
        }

        public async Task<User> CreateUserAsync(User user)
        {
            if (string.IsNullOrEmpty(user.LoginCode))
            {
                user.LoginCode = _loginCodeGenerator.GenerateLoginCode(user.Role);
            }

            user.CreatedAt = DateTime.UtcNow;
            user.IsActive = true;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }
    }
}