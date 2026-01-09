using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class CartDetails
    {
        [ForeignKey("Cart")]
        public int CartId { get; set; }
        public Cart Cart { get; set; }
        [ForeignKey("Medicine")]
        public int MedicineId { get; set; }
        public Medicine medicine { get; set; }

        [Required]
        public string medicineName { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }

        public int quantity { get; set; }
    }
}
