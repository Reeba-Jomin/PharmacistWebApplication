using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Order
    {
        [Key]
        public int orderId { get; set; }
        [ForeignKey("User")]
        public int customerId { get; set; }
        public User User { get; set; }
        [ForeignKey("Pharmacist")]
        public int phId { get; set; }
        public Pharmacist pharmacist { get; set; }
        [Required]
        public decimal OverallPrice { get; set; }
        [Required]
        public string doctorName { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Validated"; // Tablet, Syrup, Injection
        public DateTime? expectedDelivery { get; set; }
        public DateTime? issuedDate { get; set; }
    }
}
