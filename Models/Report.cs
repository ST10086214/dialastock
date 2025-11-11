using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dialastock.Models
{
    public class Report
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        public string Title { get; set; } = string.Empty;
        public string ReportId { get; set; } = string.Empty;
        public string JobId { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string FileSize { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public bool IsPublic { get; set; } = true;
    }
}