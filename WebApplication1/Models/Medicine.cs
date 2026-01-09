using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
namespace WebApplication1.Models
{
    public class Medicine
    {
        [Key]
        public int MedicineId { get; set; }

        [Required]
        public string MedicineName { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = "Tablet"; // Tablet, Syrup, Injection

        [Required]
        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public DateTime? ExpiryDate { get; set; }
        public required string ImagePath {  get; set; }
        [NotMapped]
        public required IFormFile ImageFile {  get; set; }
    }
}
