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
            return View();
        }
        [HttpPost]
        public IActionResult Checkout()
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
            {
                return RedirectToAction("Login", "Account"); 
            }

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