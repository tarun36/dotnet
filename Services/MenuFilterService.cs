using Group5ECommerceApp.Models;
using Group5ECommerceApp.Models.QueryParameters;

namespace Group5ECommerceApp.Services
{
    public class MenuFilterService : FilterSortService<Menu, MenuQueryParameters>
    {
        public override IQueryable<Menu> ApplyFilters(IQueryable<Menu> query, MenuQueryParameters parameters)
        {
            // Search filter
            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                query = query.Where(m => m.MenuTitle.Contains(parameters.SearchTerm) ||
                                        m.Link.Contains(parameters.SearchTerm) ||
                                        m.Type.Contains(parameters.SearchTerm));
            }

            // Type filter
            if (!string.IsNullOrEmpty(parameters.Type))
            {
                query = query.Where(m => m.Type == parameters.Type);
            }

            // Has link filter
            if (parameters.HasLink.HasValue)
            {
                if (parameters.HasLink.Value)
                {
                    query = query.Where(m => !string.IsNullOrEmpty(m.Link));
                }
                else
                {
                    query = query.Where(m => string.IsNullOrEmpty(m.Link));
                }
            }

            // External link filter
            if (parameters.IsExternalLink.HasValue)
            {
                if (parameters.IsExternalLink.Value)
                {
                    query = query.Where(m => m.Link.StartsWith("http") || m.Link.StartsWith("https"));
                }
                else
                {
                    query = query.Where(m => !m.Link.StartsWith("http") && !m.Link.StartsWith("https"));
                }
            }

            return query;
        }

        protected override IQueryable<Menu> ApplyCustomSorting(IQueryable<Menu> query, MenuQueryParameters parameters)
        {
            return parameters.SortBy?.ToLower() switch
            {
                _ => query.OrderBy(m => m.MenuTitle)
            };
        }
    }
}