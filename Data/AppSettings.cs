namespace dialastock.Models
{
    public class AppSettings
    {
        public string ApplicationName { get; set; } = "Dial a Stocktaker";
        public string Version { get; set; } = "1.0.0";
        public bool RequireEmailConfirmation { get; set; } = false;
        public int SessionTimeoutMinutes { get; set; } = 60;
    }
}