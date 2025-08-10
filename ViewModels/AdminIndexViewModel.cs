using Group5ECommerceApp.Models.Common;
using Group5ECommerceApp.Models.QueryParameters;

namespace Group5ECommerceApp.ViewModels
{
    public class AdminIndexViewModel<T, TQueryParams> 
        where T : class 
        where TQueryParams : BaseQueryParameters, new()
    {
        public PagedResult<T> PagedResult { get; set; } = new();
        public TQueryParams QueryParameters { get; set; } = new();
        public string EntityName { get; set; } = typeof(T).Name;
        public string ControllerName { get; set; } = string.Empty;
        public Dictionary<string, object> AdditionalData { get; set; } = new();
        
        // Helper methods for views
        public string GetSortUrl(string column, string baseUrl = "") 
        {
            if (string.IsNullOrEmpty(baseUrl))
                baseUrl = $"/Admin/{ControllerName}";
            return QueryParameters.GetSortUrl(column, baseUrl);
        }
        
        public string GetSortDirection(string column) 
        {
            return QueryParameters.GetSortDirection(column);
        }
        
        public string GetSortIcon(string column)
        {
            var direction = GetSortDirection(column);
            return direction switch
            {
                "asc" => "fas fa-sort-up",
                "desc" => "fas fa-sort-down",
                _ => "fas fa-sort text-muted"
            };
        }
    }
}