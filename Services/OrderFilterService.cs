using Group5ECommerceApp.Models;
using Group5ECommerceApp.Models.QueryParameters;
using Microsoft.EntityFrameworkCore;

namespace Group5ECommerceApp.Services
{
    public class OrderFilterService : FilterSortService<Order, OrderQueryParameters>
    {
        public override IQueryable<Order> ApplyFilters(IQueryable<Order> query, OrderQueryParameters parameters)
        {
            // Search filter
            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                query = query.Where(o => o.FirstName.Contains(parameters.SearchTerm) ||
                                        o.LastName.Contains(parameters.SearchTerm) ||
                                        o.Email.Contains(parameters.SearchTerm) ||
                                        o.Phone.Contains(parameters.SearchTerm) ||
                                        o.CompanyName.Contains(parameters.SearchTerm));
            }

            // Status filter
            if (!string.IsNullOrEmpty(parameters.Status))
            {
                query = query.Where(o => o.Status == parameters.Status);
            }

            // Date range filter
            if (parameters.StartDate.HasValue)
            {
                query = query.Where(o => o.CreateDate >= parameters.StartDate.Value);
            }
            if (parameters.EndDate.HasValue)
            {
                query = query.Where(o => o.CreateDate <= parameters.EndDate.Value);
            }

            // Total range filter
            if (parameters.MinTotal.HasValue)
            {
                query = query.Where(o => o.Total >= parameters.MinTotal.Value);
            }
            if (parameters.MaxTotal.HasValue)
            {
                query = query.Where(o => o.Total <= parameters.MaxTotal.Value);
            }

            // Country filter
            if (!string.IsNullOrEmpty(parameters.Country))
            {
                query = query.Where(o => o.Country.Contains(parameters.Country));
            }

            // City filter
            if (!string.IsNullOrEmpty(parameters.City))
            {
                query = query.Where(o => o.City.Contains(parameters.City));
            }

            // User filter
            if (!string.IsNullOrEmpty(parameters.UserId))
            {
                query = query.Where(o => o.UserId == parameters.UserId);
            }

            return query;
        }

        protected override IQueryable<Order> ApplyCustomSorting(IQueryable<Order> query, OrderQueryParameters parameters)
        {
            return parameters.SortBy?.ToLower() switch
            {
                "user" => parameters.SortDescending
                    ? query.OrderByDescending(o => o.User.Email)
                    : query.OrderBy(o => o.User.Email),
                "useremail" => parameters.SortDescending
                    ? query.OrderByDescending(o => o.User.Email)
                    : query.OrderBy(o => o.User.Email),
                "createdate" => parameters.SortDescending
                    ? query.OrderByDescending(o => o.CreateDate)
                    : query.OrderBy(o => o.CreateDate),
                _ => query.OrderByDescending(o => o.CreateDate ?? DateTime.MinValue)
            };
        }
    }
}