using System.Diagnostics;
using Group5ECommerceApp.Models;
using Group5ECommerceApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Group5ECommerceApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ECommerceContext _context;

        public HomeController(ILogger<HomeController> logger, ECommerceContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var products = _context.Products
                .OrderByDescending(p => p.IsFeatured)
                .ThenByDescending(p => p.Id)
                .ToList();

            var viewModel = new HomeIndexViewModel
            {
                Banners = _context.Banners.ToList(),
                BestSellingProducts = products.Take(8).ToList(),
                NewArrivalProducts = products.Take(8).ToList()
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
