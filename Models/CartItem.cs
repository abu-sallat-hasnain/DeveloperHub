using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeveloperHub.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        // Kaun si product add hui hai uski ID
        [Required]
        public int ProductId { get; set; }

        // Relationship taake hum product ka naam, price, aur image nikal sakein
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        // Customer ne kitni quantity add ki hai (e.g., 1, 2, 5)
        [Required]
        [Range(1, 100, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        // Abhi ke liye hum single-user ya guest cart bana rahe hain
        public string SessionId { get; set; } = string.Empty;
    }
}