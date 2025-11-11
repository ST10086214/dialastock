using dialastock.Models;

namespace dialastock.Services
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string loginCode, string password);
        Task<User?> GetUserByIdAsync(int id);
        Task<bool> UserExistsAsync(string loginCode);
        Task<User> CreateUserAsync(User user);
    }
}