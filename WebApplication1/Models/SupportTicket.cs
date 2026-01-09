using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class SupportTicket
    {
        [Key]
        public int ticketId { get; set; }
        [ForeignKey("User")]
        public int customerId { get; set; }
        public User User { get; set; }
        [ForeignKey("Pharmacist")]
        public int phId { get; set; }
        public Pharmacist pharmacist { get; set; }
        [Required]
        public string issueDescription { get; set; } = string.Empty;

        [Required]
        public string ticketStatus { get; set; } = "OPEN"; // Tablet, Syrup, Injection
        public DateTime? createdDate { get; set; }
        public DateTime? resolvedDate { get; set; }
    }
}
