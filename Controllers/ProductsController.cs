using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using VyVyStore.Services;

namespace VyVyStore.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            var products = categoryId.HasValue 
                ? await _productService.GetProductsByCategoryAsync(categoryId.Value) 
                : await _productService.GetAllProductsAsync();
            
            ViewBag.Categories = await _productService.GetCategoriesAsync();
            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            
            return View(product);
        }
    }
}
