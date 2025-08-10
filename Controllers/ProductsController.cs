using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Group5ECommerceApp.Models;
using Group5ECommerceApp.Models.ViewModels;

namespace Group5ECommerceApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ECommerceContext _context;

        public ProductsController(ECommerceContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? q,
            string? category,
            string? sort = "popular",
            int page = 1,
            int pageSize = 12)
        {
            // Validate and clamp parameters
            page = Math.Max(1, page);
            pageSize = Math.Min(48, Math.Max(1, pageSize));

            // Start with base query including Category
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(q))
            {
                query = query.Where(p => 
                    p.Title != null && p.Title.Contains(q) ||
                    p.Description != null && p.Description.Contains(q));
            }

            // Apply category filter
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(p => p.Category != null && 
                    p.Category.CategoryName != null && 
                    p.Category.CategoryName.ToLower() == category.ToLower());
            }

            // Apply sorting
            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "newest" => query.OrderByDescending(p => p.Id), // Using Id as proxy for CreatedAt
                _ => query.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.Id) // popular fallback
            };

            // Get total count for pagination
            var totalItems = await query.CountAsync();

            // Apply pagination
            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Get all categories for filter dropdown
            var categories = await _context.Categories.ToListAsync();

            // Create view model
            var viewModel = new ProductsIndexViewModel
            {
                Items = products,
                Categories = categories,
                Q = q,
                Category = category,
                Sort = sort,
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling((double)totalItems / pageSize)
            };

            return View(viewModel);
        }

        // GET /shop redirects to /products
        public IActionResult Shop()
        {
            return RedirectToAction(nameof(Index));
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductGalleries)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/QuickView/5 - For AJAX quick view modal
        public async Task<IActionResult> QuickView(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return PartialView("_QuickView", product);
        }

        // GET: Products/Search - For AJAX search suggestions
        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrEmpty(q) || q.Length < 2)
            {
                return Json(new { suggestions = new string[0] });
            }

            var suggestions = await _context.Products
                .Where(p => p.Title != null && p.Title.Contains(q))
                .Select(p => p.Title)
                .Take(5)
                .ToListAsync();

            return Json(new { suggestions });
        }

        // GET: Products/RelatedProducts/5 - For AJAX related products
        public async Task<IActionResult> RelatedProducts(int? id, int count = 4)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var relatedProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Id != id && p.CategoryId == product.CategoryId)
                .OrderByDescending(p => p.IsFeatured)
                .Take(count)
                .ToListAsync();

            return PartialView("_RelatedProducts", relatedProducts);
        }
    }
}
