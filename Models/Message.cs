using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dialastock.Models
{
    public class Message
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Sender { get; set; } = string.Empty;
        public string SenderRole { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public int UserId { get; set; }
    }
}