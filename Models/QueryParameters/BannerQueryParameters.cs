namespace Group5ECommerceApp.Models.QueryParameters
{
    public class BannerQueryParameters : BaseQueryParameters
    {
        public string? Position { get; set; }
        public short? MinPriority { get; set; }
        public short? MaxPriority { get; set; }
        public bool? HasImage { get; set; }
        public bool? HasLink { get; set; }

        protected override void AddEntitySpecificParameters(List<string> queryParams)
        {
            if (!string.IsNullOrEmpty(Position))
                queryParams.Add($"position={Uri.EscapeDataString(Position)}");
            
            if (MinPriority.HasValue)
                queryParams.Add($"minPriority={MinPriority.Value}");
            
            if (MaxPriority.HasValue)
                queryParams.Add($"maxPriority={MaxPriority.Value}");
            
            if (HasImage.HasValue)
                queryParams.Add($"hasImage={HasImage.Value}");
            
            if (HasLink.HasValue)
                queryParams.Add($"hasLink={HasLink.Value}");
        }
    }
}