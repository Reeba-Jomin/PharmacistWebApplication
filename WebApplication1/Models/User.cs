using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class User
    {
        [Key]
        public int customerId { get; set; }

        [Required]
        public string name { get; set; } = string.Empty;
        [Required]
        public string email { get; set; } = string.Empty;
        [Required]
        public string password { get; set; } = string.Empty;
        [Required]
        public string phone { get; set; } = string.Empty;
        [Required]
        public string address { get; set; } = string.Empty;

        [Required]
        public  string status { get; set; }  
        [Required]
        public string role { get; set; } = "CUSTOMER"; // Tablet, Syrup, Injection

        
    }
}

