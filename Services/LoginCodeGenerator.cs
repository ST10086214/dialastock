namespace dialastock.Services
{
    public class LoginCodeGenerator : ILoginCodeGenerator
    {
        public string GenerateLoginCode(string role)
        {
            string prefix = role.ToUpper() switch
            {
                "ADMIN" => "ADM",
                "MANAGER" => "MGR",
                "COORDINATOR" => "COR",
                "SCANNER" => "SCN",
                "STOCKTAKER" => "STK",
                "CLIENT" => "CLT",
                _ => "USR"
            };

            string randomPart = Guid.NewGuid().ToString("N")[..7].ToUpper();
            return $"{prefix}-{randomPart}";
        }
    }
}