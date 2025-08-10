namespace Group5ECommerceApp.Models.QueryParameters
{
    public abstract class BaseQueryParameters
    {
        public string? SearchTerm { get; set; }
        public string SortBy { get; set; } = "id";
        public bool SortDescending { get; set; } = false;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string GetSortDirection(string column)
        {
            if (SortBy?.ToLower() == column.ToLower())
            {
                return SortDescending ? "desc" : "asc";
            }
            return "";
        }

        public string GetSortUrl(string column, string baseUrl, bool preserveFilters = true)
        {
            var isCurrentColumn = SortBy?.ToLower() == column.ToLower();
            var newSortDescending = isCurrentColumn ? !SortDescending : false;
            
            var queryParams = new List<string>();
            
            if (preserveFilters)
            {
                if (!string.IsNullOrEmpty(SearchTerm))
                    queryParams.Add($"searchTerm={Uri.EscapeDataString(SearchTerm)}");
                
                // Add entity-specific parameters (to be overridden in derived classes)
                AddEntitySpecificParameters(queryParams);
            }
            
            queryParams.Add($"sortBy={column}");
            if (newSortDescending)
                queryParams.Add("sortDescending=true");
            
            queryParams.Add($"pageNumber=1"); // Reset to first page when sorting
            
            return $"{baseUrl}?{string.Join("&", queryParams)}";
        }

        protected virtual void AddEntitySpecificParameters(List<string> queryParams)
        {
            // Override in derived classes to add entity-specific parameters
        }
    }
}