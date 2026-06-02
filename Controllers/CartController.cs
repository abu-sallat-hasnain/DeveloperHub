using DeveloperHub.Data;
using DeveloperHub.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace DeveloperHub.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Abhi ke liye hum yahan cart ki logic likhenge
            return View();
        }
        [HttpPost]
        public IActionResult Checkout()
        {
            // 1. Check karein ke user login hai ya nahi
            int? customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
            {
                return RedirectToAction("Login", "Account"); // Login nahi hai to wahan bhej do
            }

            // 2. Order create karein
            var order = new Order
            {
                CustomerId = (int)customerId,
                OrderDate = DateTime.Now,
                Status = "Pending"
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            return RedirectToAction("OrderSuccess");
        }
    }
}