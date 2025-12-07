using aspLesson4.Contexts;
using aspLesson4.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace aspLesson4.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductDbContext  _context;

        public HomeController(ProductDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var products = _context.Products.Select(p => new ProductViewModel { Name = p.Name, Price = p.Price });
            var categoeries = _context.Categories.Select(c => new CategoryViewModel { Title = c.Title });
            var vm = new ProductCategoryListViewModel
            {
                Products = products,
                Categories = categoeries
            };
            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
