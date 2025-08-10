using Group5ECommerceApp.Models;
using Group5ECommerceApp.Models.QueryParameters;
using Microsoft.EntityFrameworkCore;

namespace Group5ECommerceApp.Services
{
    public class ProductFilterService : FilterSortService<Product, ProductQueryParameters>
    {
        public override IQueryable<Product> ApplyFilters(IQueryable<Product> query, ProductQueryParameters parameters)
        {
            // Search filter
            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                query = query.Where(p => p.Title.Contains(parameters.SearchTerm) || 
                                        p.Description.Contains(parameters.SearchTerm) ||
                                        p.FullDesc.Contains(parameters.SearchTerm));
            }

            // Category filter
            if (parameters.CategoryId.HasValue && parameters.CategoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == parameters.CategoryId.Value);
            }

            // Price range filter
            if (parameters.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= parameters.MinPrice.Value);
            }
            if (parameters.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= parameters.MaxPrice.Value);
            }

            // Featured filter
            if (parameters.IsFeatured.HasValue)
            {
                query = query.Where(p => p.IsFeatured == parameters.IsFeatured.Value);
            }

            // Quantity range filter
            if (parameters.MinQty.HasValue)
            {
                query = query.Where(p => p.Qty >= parameters.MinQty.Value);
            }
            if (parameters.MaxQty.HasValue)
            {
                query = query.Where(p => p.Qty <= parameters.MaxQty.Value);
            }

            // In stock filter
            if (parameters.InStock.HasValue)
            {
                if (parameters.InStock.Value)
                {
                    query = query.Where(p => p.Qty > 0);
                }
                else
                {
                    query = query.Where(p => p.Qty <= 0);
                }
            }

            return query;
        }

        protected override IQueryable<Product> ApplyCustomSorting(IQueryable<Product> query, ProductQueryParameters parameters)
        {
            return parameters.SortBy?.ToLower() switch
            {
                "category" => parameters.SortDescending 
                    ? query.OrderByDescending(p => p.Category.CategoryName)
                    : query.OrderBy(p => p.Category.CategoryName),
                "categoryname" => parameters.SortDescending 
                    ? query.OrderByDescending(p => p.Category.CategoryName)
                    : query.OrderBy(p => p.Category.CategoryName),
                _ => query.OrderBy(p => p.Id)
            };
        }
    }
}