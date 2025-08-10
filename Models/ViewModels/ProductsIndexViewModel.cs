using Group5ECommerceApp.Models;

namespace Group5ECommerceApp.Models.ViewModels
{
    public class ProductsIndexViewModel
    {
        public IEnumerable<Product> Items { get; set; } = new List<Product>();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        
        // Search and filter parameters
        public string? Q { get; set; }
        public string? Category { get; set; }
        public string Sort { get; set; } = "popular";
        
        // Pagination
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        
        // Computed properties
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
        public int StartPage => Math.Max(1, Page - 2);
        public int EndPage => Math.Min(TotalPages, Page + 2);
    }
}
