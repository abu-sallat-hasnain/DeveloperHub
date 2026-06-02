using Microsoft.AspNetCore.Mvc;
using DeveloperHub.Data;
using DeveloperHub.Models;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http; // Session ke liye zaroori

namespace DeveloperHub.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==================== MAIN INDEX (PRODUCTS LIST) ====================
        [Route("products")]
        public IActionResult Index(string searchQuery, decimal? maxPrice, bool admin = false)
        {
            // Admin status ko Session se check karein taake har jagah consistent rahe
            ViewData["IsAdmin"] = HttpContext.Session.GetString("IsAdmin") == "true";

            var productsQuery = _context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(searchQuery))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(searchQuery) || p.Description.Contains(searchQuery));
            }

            if (maxPrice.HasValue && maxPrice.Value > 0)
            {
                productsQuery = productsQuery.Where(p => p.Price <= maxPrice.Value);
            }

            var productsList = productsQuery.ToList();

            ViewData["CurrentSearch"] = searchQuery;
            ViewData["CurrentPrice"] = maxPrice;

            return View(productsList);
        }

        // ==================== PRODUCT DETAILS ====================
        [HttpGet("product/details/{id}")]
        public IActionResult Details(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        // ==================== CREATE PRODUCT ====================
        [HttpGet("product/create")]
        public IActionResult Create() => View();

        [HttpPost("product/create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        // ==================== EDIT PRODUCT ====================
        [HttpGet("product/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost("product/edit/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(product);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        // ==================== DELETE PRODUCT ====================
        [HttpPost("product/delete/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ==================== CART LOGIC ====================
        [HttpPost("product/addtocart")]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            var existingCartItem = _context.CartItems.FirstOrDefault(c => c.ProductId == productId);
            if (existingCartItem != null)
            {
                existingCartItem.Quantity += quantity;
            }
            else
            {
                _context.CartItems.Add(new CartItem { ProductId = productId, Quantity = quantity, SessionId = "GuestUser" });
            }
            _context.SaveChanges();
            return RedirectToAction("Cart");
        }

        [HttpGet("cart")]
        public IActionResult Cart()
        {
            var cartItems = _context.CartItems.Include(c => c.Product).ToList();
            ViewData["TotalBill"] = cartItems.Sum(i => i.Product != null ? i.Product.Price * i.Quantity : 0);
            return View(cartItems);
        }

        [HttpPost("cart/remove/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int id)
        {
            var cartItem = _context.CartItems.Find(id);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                _context.SaveChanges();
            }
            return RedirectToAction("Cart");
        }

        // ==================== CHECKOUT ====================
        [HttpGet("checkout")]
        public IActionResult Checkout()
        {
            var cartItems = _context.CartItems.Include(c => c.Product).ToList();
            if (!cartItems.Any()) return RedirectToAction("Cart");
            ViewData["TotalBill"] = cartItems.Sum(i => i.Product != null ? i.Product.Price * i.Quantity : 0);
            return View();
        }

        [HttpPost("checkout")]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(Order order)
        {
            var cartItems = _context.CartItems.Include(c => c.Product).ToList();
            if (!cartItems.Any()) return RedirectToAction("Index");

            // 1. Session se CustomerId uthayen
            var customerId = HttpContext.Session.GetInt32("CustomerId");

            // 2. Order object mein CustomerId assign karein
            if (customerId != null)
            {
                order.CustomerId = customerId.Value;
            }

            order.TotalAmount = cartItems.Sum(i => i.Product != null ? i.Product.Price * i.Quantity : 0);
            order.OrderDate = DateTime.Now;
            order.Status = "Received";

            // 3. Order save karein
            _context.Orders.Add(order);
            _context.SaveChanges();

            // 4. Order Items save karein
            foreach (var item in cartItems)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Product?.Price ?? 0
                });

                if (item.Product != null)
                {
                    item.Product.Stock = Math.Max(0, item.Product.Stock - item.Quantity);
                }
            }

            _context.CartItems.RemoveRange(cartItems);
            _context.SaveChanges();

            TempData["OrderSuccess"] = $"Thank you, {order.CustomerName}! Order placed successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet("my-orders")]
        public IActionResult MyOrders()
        {
            // Anonymous object ki bajaye direct Order model use karein
            var customerOrders = _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View("MyOrders", customerOrders);
        }
    }
}
 