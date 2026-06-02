using DeveloperHub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeveloperHub.Controllers
{
    [Route("Admin")]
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

        [HttpGet("GetOrderItems/{id}")]
        public IActionResult GetOrderItems(int id)
        {
            try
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
            catch (Exception)
            {
                return StatusCode(500, "Error loading data!");
            }
        }

        [HttpPost("UpdateOrderStatus")]
        public IActionResult UpdateOrderStatus(int orderId, string status)
        {
            try
            {
                var order = _context.Orders.FirstOrDefault(o => o.Id == orderId);
                if (order != null)
                {
                    order.Status = status;
                    _context.SaveChanges();
                    return Ok();
                }
                return NotFound();
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }

        public IActionResult Login() => View();

        [HttpPost("Login")]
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

        [HttpGet("Logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}