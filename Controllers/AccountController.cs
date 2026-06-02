using Microsoft.AspNetCore.Mvc;
using DeveloperHub.Data;
using DeveloperHub.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace DeveloperHub.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- REGISTER ---
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(Customer customer)
        {
            if (ModelState.IsValid)
            {
                if (_context.Customers.Any(c => c.Email == customer.Email))
                {
                    ViewBag.Error = "Email pehle se registered hai!";
                    return View();
                }

                _context.Customers.Add(customer);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(customer);
        }

        // --- LOGIN ---
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Customers.FirstOrDefault(c => c.Email == email && c.Password == password);

            if (user != null)
            {
                // Yahan User ki ID Session mein set ho rahi hai
                HttpContext.Session.SetInt32("CustomerId", user.Id);
                HttpContext.Session.SetString("CustomerName", user.Name);

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid Login Details");
            return View();
        }
        // --- LOGOUT ---
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // --- API: Single Unified Order Items Method ---
        [HttpGet]
        public IActionResult GetOrderItems(int orderId)
        {
            // Pehle data le kar aao
            var items = _context.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == orderId)
                .ToList(); // Pehle list bana lo

            // Phir JSON mein convert karo
            var result = items.Select(oi => new
            {
                price = oi.Price,
                quantity = oi.Quantity,
                productName = oi.Product != null ? oi.Product.Name : "N/A",
                imageUrl = oi.Product != null ? oi.Product.ImageUrl : "/images/no-image.png"
            }).ToList();

            return Json(result);
        }
    }
}