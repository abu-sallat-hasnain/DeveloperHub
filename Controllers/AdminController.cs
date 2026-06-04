using DeveloperHub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeveloperHub.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult ManageOrders()
        {
            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.TotalProducts = _context.Products.Count();
            ViewBag.PendingOrders = _context.Orders.Count(o => o.Status == "Pending" || o.Status == "Received");

            var orders = _context.Orders.OrderByDescending(o => o.OrderDate).ToList();
            return View(orders);
        }

        [HttpGet]
        public IActionResult GetOrderItems(int id)
        {
            var items = _context.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == id)
                .Select(oi => new {
                    productName = oi.Product != null ? oi.Product.Name : "N/A",
                    price = oi.Price,
                    qty = oi.Quantity,
                    total = oi.Price * oi.Quantity
                })
                .ToList();

            return Json(items);
        }

        [HttpPost]
        public IActionResult UpdateOrderStatus(int orderId, string status)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order != null)
            {
                order.Status = status;
                _context.SaveChanges();
                return Json(new { success = true }); 
            }
            return Json(new { success = false, message = "Order not found" });
        }

     
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "admin123")
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("ManageOrders");
            }
            ViewBag.Error = "Galat Password!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}