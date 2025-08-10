using Group5ECommerceApp.Models;
using Group5ECommerceApp.Models.QueryParameters;

namespace Group5ECommerceApp.Services
{
    public class BannerFilterService : FilterSortService<Banner, BannerQueryParameters>
    {
        public override IQueryable<Banner> ApplyFilters(IQueryable<Banner> query, BannerQueryParameters parameters)
        {
            // Search filter
            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                query = query.Where(b => b.Title.Contains(parameters.SearchTerm) ||
                                        b.SubTitle.Contains(parameters.SearchTerm) ||
                                        b.Link.Contains(parameters.SearchTerm));
            }

            // Position filter
            if (!string.IsNullOrEmpty(parameters.Position))
            {
                query = query.Where(b => b.Position == parameters.Position);
            }

            // Priority range filter
            if (parameters.MinPriority.HasValue)
            {
                query = query.Where(b => b.Priority >= parameters.MinPriority.Value);
            }
            if (parameters.MaxPriority.HasValue)
            {
                query = query.Where(b => b.Priority <= parameters.MaxPriority.Value);
            }

            // Has image filter
            if (parameters.HasImage.HasValue)
            {
                if (parameters.HasImage.Value)
                {
                    query = query.Where(b => !string.IsNullOrEmpty(b.ImageName));
                }
                else
                {
                    query = query.Where(b => string.IsNullOrEmpty(b.ImageName));
                }
            }

            // Has link filter
            if (parameters.HasLink.HasValue)
            {
                if (parameters.HasLink.Value)
                {
                    query = query.Where(b => !string.IsNullOrEmpty(b.Link));
                }
                else
                {
                    query = query.Where(b => string.IsNullOrEmpty(b.Link));
                }
            }

            return query;
        }

        protected override IQueryable<Banner> ApplyCustomSorting(IQueryable<Banner> query, BannerQueryParameters parameters)
        {
            return parameters.SortBy?.ToLower() switch
            {
                _ => query.OrderBy(b => b.Priority ?? int.MaxValue).ThenBy(b => b.Id)
            };
        }
    }
}