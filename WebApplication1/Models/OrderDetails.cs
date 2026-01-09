using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class OrderDetails
    {
        [ForeignKey("Order")]
        public int orderId { get; set; }
        public Order Order { get; set; }

        [Required]
        public string medicineName { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = "Tablet"; // Tablet, Syrup, Injection

        [Required]
        public decimal Price { get; set; }

        public int quantity { get; set; }

        
    }
}
