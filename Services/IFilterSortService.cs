using Group5ECommerceApp.Models.Common;
using Group5ECommerceApp.Models.QueryParameters;

namespace Group5ECommerceApp.Services
{
    public interface IFilterSortService<T, TQueryParams> 
        where T : class 
        where TQueryParams : BaseQueryParameters
    {
        IQueryable<T> ApplyFilters(IQueryable<T> query, TQueryParams parameters);
        IQueryable<T> ApplySorting(IQueryable<T> query, TQueryParams parameters);
        Task<PagedResult<T>> GetPagedResultAsync(IQueryable<T> query, TQueryParams parameters);
    }
}