using System.ComponentModel.DataAnnotations;

namespace dialastock.Models
{
    public class Job
    {
        [Key]
        public string Id { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Team { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Progress { get; set; }
    }

    public class JobStatus
    {
        public const string Scheduled = "Scheduled";
        public const string InProgress = "In Progress";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
    }
}