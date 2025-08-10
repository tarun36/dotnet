using Group5ECommerceApp.Models.Common;
using Group5ECommerceApp.Models.QueryParameters;
using System.Linq.Expressions;
using System.Reflection;

namespace Group5ECommerceApp.Services
{
    public abstract class FilterSortService<T, TQueryParams> : IFilterSortService<T, TQueryParams>
        where T : class
        where TQueryParams : BaseQueryParameters
    {
        public abstract IQueryable<T> ApplyFilters(IQueryable<T> query, TQueryParams parameters);

        public virtual IQueryable<T> ApplySorting(IQueryable<T> query, TQueryParams parameters)
        {
            if (string.IsNullOrEmpty(parameters.SortBy))
                return query;

            // Get the property to sort by
            var property = typeof(T).GetProperty(parameters.SortBy, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            
            // If property doesn't exist directly, try navigation properties
            if (property == null)
            {
                return ApplyCustomSorting(query, parameters);
            }

            // Create the lambda expression for sorting
            var parameter = Expression.Parameter(typeof(T), "x");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var lambda = Expression.Lambda(propertyAccess, parameter);

            // Apply sorting
            var methodName = parameters.SortDescending ? "OrderByDescending" : "OrderBy";
            var orderByMethod = typeof(Queryable).GetMethods()
                .Where(method => method.Name == methodName && method.GetParameters().Length == 2)
                .Single()
                .MakeGenericMethod(typeof(T), property.PropertyType);

            return (IQueryable<T>)orderByMethod.Invoke(null, new object[] { query, lambda });
        }

        protected virtual IQueryable<T> ApplyCustomSorting(IQueryable<T> query, TQueryParams parameters)
        {
            // Override in derived classes for entity-specific sorting (e.g., navigation properties)
            return query;
        }

        public virtual async Task<PagedResult<T>> GetPagedResultAsync(IQueryable<T> query, TQueryParams parameters)
        {
            // Apply filters first
            query = ApplyFilters(query, parameters);
            
            // Apply sorting
            query = ApplySorting(query, parameters);
            
            // Apply pagination
            return await PagedResult<T>.CreateAsync(query, parameters.PageNumber, parameters.PageSize);
        }
    }
}