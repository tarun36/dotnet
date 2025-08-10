using System.Collections.Generic;

namespace Group5ECommerceApp.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<Banner> Banners { get; set; } = new List<Banner>();

        public List<Product> BestSellingProducts { get; set; } = new List<Product>();

        public List<Product> NewArrivalProducts { get; set; } = new List<Product>();
    }
}


