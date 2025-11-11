namespace dialastock.Services
{
    public interface ILoginCodeGenerator
    {
        string GenerateLoginCode(string role);
    }
}