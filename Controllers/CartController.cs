using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VyVyStore.Models;
using VyVyStore.Services;

namespace VyVyStore.Controllers
{
    public class CartItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
    }

    public class CartController : Controller
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;

        public CartController(IProductService productService, IOrderService orderService)
        {
            _productService = productService;
            _orderService = orderService;
        }

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
        };

        private List<CartItem> GetCartItems()
        {
            var sessionData = HttpContext.Session.GetString("Cart");
            return string.IsNullOrEmpty(sessionData) ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(sessionData, _jsonOptions);
        }

        private void SaveCartItems(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart, _jsonOptions));
        }

        public IActionResult Index()
        {
            return View(GetCartItems());
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null) return NotFound();

            var cart = GetCartItems();
            var existingItem = cart.FirstOrDefault(c => c.Product.ProductID == productId);

            if (existingItem != null)
                existingItem.Quantity += quantity;
            else
                cart.Add(new CartItem { Product = product, Quantity = quantity });

            SaveCartItems(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.Product.ProductID == productId);
            if (item != null)
            {
                cart.Remove(item);
                SaveCartItems(cart);
            }
            return RedirectToAction("Index");
        }

        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCartItems();
            if (!cart.Any()) return RedirectToAction("Index", "Home");

            ViewBag.Total = cart.Sum(c => c.Product.Price * c.Quantity);
            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Checkout(string shippingAddress, string paymentMethod)
        {
            var cart = GetCartItems();
            if (!cart.Any()) return RedirectToAction("Index", "Home");

            var userId = int.Parse(User.FindFirstValue("UserId"));
            
            var order = new Order
            {
                UserID = userId,
                ShippingAddress = shippingAddress,
                PaymentMethod = paymentMethod,
                TotalAmount = cart.Sum(c => c.Product.Price * c.Quantity),
                OrderStatus = "Pending"
            };

            var details = cart.Select(c => new OrderDetail
            {
                ProductID = c.Product.ProductID,
                Quantity = c.Quantity,
                UnitPrice = c.Product.Price
            }).ToList();

            await _orderService.CreateOrderAsync(order, details);
            HttpContext.Session.Remove("Cart"); // Clear cart

            return RedirectToAction("OrderSuccess");
        }

        [Authorize]
        public IActionResult OrderSuccess()
        {
            return View();
        }
    }
}
