using System.ComponentModel.DataAnnotations; // Yeh line upar zaroor honi chahiye

namespace DeveloperHub.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }

        [Required] // C# ko batane ke liye ke ye field zaroori hai
        public Product Product { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}