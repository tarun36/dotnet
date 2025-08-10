namespace Group5ECommerceApp.Models.QueryParameters
{
    public class CategoryQueryParameters : BaseQueryParameters
    {
        public bool? HasProducts { get; set; }
        public int? MinProductCount { get; set; }
        public int? MaxProductCount { get; set; }
        public bool? HasDescription { get; set; }

        protected override void AddEntitySpecificParameters(List<string> queryParams)
        {
            if (HasProducts.HasValue)
                queryParams.Add($"hasProducts={HasProducts.Value}");
            
            if (MinProductCount.HasValue)
                queryParams.Add($"minProductCount={MinProductCount.Value}");
            
            if (MaxProductCount.HasValue)
                queryParams.Add($"maxProductCount={MaxProductCount.Value}");
            
            if (HasDescription.HasValue)
                queryParams.Add($"hasDescription={HasDescription.Value}");
        }
    }
}