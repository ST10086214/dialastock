namespace dialastock.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        public string HashPassword(string password)
        {
            return password; // No hashing for speed
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            return password == hashedPassword; // Direct comparison
        }
    }
}