namespace Group5ECommerceApp.Models.QueryParameters
{
    public class OrderQueryParameters : BaseQueryParameters
    {
        public string? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? MinTotal { get; set; }
        public decimal? MaxTotal { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? UserId { get; set; }

        protected override void AddEntitySpecificParameters(List<string> queryParams)
        {
            if (!string.IsNullOrEmpty(Status))
                queryParams.Add($"status={Uri.EscapeDataString(Status)}");
            
            if (StartDate.HasValue)
                queryParams.Add($"startDate={StartDate.Value:yyyy-MM-dd}");
            
            if (EndDate.HasValue)
                queryParams.Add($"endDate={EndDate.Value:yyyy-MM-dd}");
            
            if (MinTotal.HasValue)
                queryParams.Add($"minTotal={MinTotal.Value}");
            
            if (MaxTotal.HasValue)
                queryParams.Add($"maxTotal={MaxTotal.Value}");
            
            if (!string.IsNullOrEmpty(Country))
                queryParams.Add($"country={Uri.EscapeDataString(Country)}");
            
            if (!string.IsNullOrEmpty(City))
                queryParams.Add($"city={Uri.EscapeDataString(City)}");
            
            if (!string.IsNullOrEmpty(UserId))
                queryParams.Add($"userId={Uri.EscapeDataString(UserId)}");
        }
    }
}