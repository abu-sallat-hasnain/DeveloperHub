using System.ComponentModel.DataAnnotations;

namespace DeveloperHub.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } // Note: Real project mein hum isay hash karenge
    }
}