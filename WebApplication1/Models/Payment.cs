using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Payment
    {
        [Key]
        public int paymentId { get; set; }
        [ForeignKey("User")]
        public int customerId { get; set; }
        public User User { get; set; }
        [Required]
        public string paymentAmount { get; set; } = string.Empty;

        [Required]
        public string paymentStatus { get; set; } = "Success"; // Tablet, Syrup, Injection

        

        public DateTime? paymentDate { get; set; }
    }
}
