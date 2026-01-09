using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Pharmacist
    {
        [Key]
        public int phId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string specialization { get; set; } = string.Empty;
        [Required]
        public string email { get; set; } = string.Empty;
        [Required]
        public string password { get; set; } = string.Empty;
        [Required]
        public string phone { get; set; } = string.Empty;
        [Required]
        public string role { get; set; } = "Pharmacist"; // Tablet, Syrup, Injection

        public string availability { get; set; } = "Active";
    }
}
