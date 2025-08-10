namespace Group5ECommerceApp.Models.QueryParameters
{
    public class MenuQueryParameters : BaseQueryParameters
    {
        public string? Type { get; set; }
        public bool? HasLink { get; set; }
        public bool? IsExternalLink { get; set; }

        protected override void AddEntitySpecificParameters(List<string> queryParams)
        {
            if (!string.IsNullOrEmpty(Type))
                queryParams.Add($"type={Uri.EscapeDataString(Type)}");
            
            if (HasLink.HasValue)
                queryParams.Add($"hasLink={HasLink.Value}");
            
            if (IsExternalLink.HasValue)
                queryParams.Add($"isExternalLink={IsExternalLink.Value}");
        }
    }
}