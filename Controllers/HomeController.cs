using Microsoft.AspNetCore.Mvc;
using DeveloperHub.Data;

namespace DeveloperHub.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Home / Landing Page
        public IActionResult Index()
        {
            return View();
        }

        // 2. Privacy Policy Page
        public IActionResult Privacy()
        {
            return View();
        }
    }
}