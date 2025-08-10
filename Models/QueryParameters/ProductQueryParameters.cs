namespace Group5ECommerceApp.Models.QueryParameters
{
    public class ProductQueryParameters : BaseQueryParameters
    {
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? IsFeatured { get; set; }
        public int? MinQty { get; set; }
        public int? MaxQty { get; set; }
        public bool? InStock { get; set; }

        protected override void AddEntitySpecificParameters(List<string> queryParams)
        {
            if (CategoryId.HasValue && CategoryId.Value > 0)
                queryParams.Add($"categoryId={CategoryId.Value}");
            
            if (MinPrice.HasValue)
                queryParams.Add($"minPrice={MinPrice.Value}");
            
            if (MaxPrice.HasValue)
                queryParams.Add($"maxPrice={MaxPrice.Value}");
            
            if (IsFeatured.HasValue)
                queryParams.Add($"isFeatured={IsFeatured.Value}");
            
            if (MinQty.HasValue)
                queryParams.Add($"minQty={MinQty.Value}");
            
            if (MaxQty.HasValue)
                queryParams.Add($"maxQty={MaxQty.Value}");
            
            if (InStock.HasValue)
                queryParams.Add($"inStock={InStock.Value}");
        }
    }
}