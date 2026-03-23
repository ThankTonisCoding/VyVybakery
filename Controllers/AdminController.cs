using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using VyVyStore.Data;
using Microsoft.EntityFrameworkCore;

namespace VyVyStore.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin() => User.FindFirst(ClaimTypes.Role)?.Value == "Admin";

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return Forbid();

            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.TotalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount);
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            
            return View();
        }

        public async Task<IActionResult> Products()
        {
            if (!IsAdmin()) return Forbid();
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Orders()
        {
            if (!IsAdmin()) return Forbid();
            var orders = await _context.Orders.Include(o => o.User).OrderByDescending(o => o.OrderDate).ToListAsync();
            return View(orders);
        }
    }
}
