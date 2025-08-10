using Group5ECommerceApp.Models;
using Group5ECommerceApp.Models.QueryParameters;
using Microsoft.EntityFrameworkCore;

namespace Group5ECommerceApp.Services
{
    public class CategoryFilterService : FilterSortService<Category, CategoryQueryParameters>
    {
        public override IQueryable<Category> ApplyFilters(IQueryable<Category> query, CategoryQueryParameters parameters)
        {
            // Search filter
            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                query = query.Where(c => c.CategoryName.Contains(parameters.SearchTerm) ||
                                        c.Description.Contains(parameters.SearchTerm));
            }

            // Has products filter
            if (parameters.HasProducts.HasValue)
            {
                if (parameters.HasProducts.Value)
                {
                    query = query.Where(c => c.Products.Any());
                }
                else
                {
                    query = query.Where(c => !c.Products.Any());
                }
            }

            // Product count range filter
            if (parameters.MinProductCount.HasValue)
            {
                query = query.Where(c => c.Products.Count() >= parameters.MinProductCount.Value);
            }
            if (parameters.MaxProductCount.HasValue)
            {
                query = query.Where(c => c.Products.Count() <= parameters.MaxProductCount.Value);
            }

            // Has description filter
            if (parameters.HasDescription.HasValue)
            {
                if (parameters.HasDescription.Value)
                {
                    query = query.Where(c => !string.IsNullOrEmpty(c.Description));
                }
                else
                {
                    query = query.Where(c => string.IsNullOrEmpty(c.Description));
                }
            }

            return query;
        }

        protected override IQueryable<Category> ApplyCustomSorting(IQueryable<Category> query, CategoryQueryParameters parameters)
        {
            return parameters.SortBy?.ToLower() switch
            {
                "productcount" => parameters.SortDescending
                    ? query.OrderByDescending(c => c.Products.Count())
                    : query.OrderBy(c => c.Products.Count()),
                _ => query.OrderBy(c => c.CategoryName)
            };
        }
    }
}