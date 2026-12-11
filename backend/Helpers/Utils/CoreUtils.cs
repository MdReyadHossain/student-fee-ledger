using Microsoft.EntityFrameworkCore;

namespace backend_asp_template.Helpers.Utils
{
    public class CoreUtils
    {
        public static async Task<WithPagination<T>> GetPaginatedListAsync<T>(
        IQueryable<T> query,
        int page,
        int perPage,
        Func<IQueryable<T>, IOrderedQueryable<T>> orderBy)
        where T : class
        {
            if (orderBy != null)
            {
                query = orderBy(query);
            }

            var count = await query.CountAsync();
            var items = await query
                .Skip((page - 1) * perPage)
                .Take(perPage)
                .ToListAsync();

            return new WithPagination<T>
            {
                Rows = items,
                Count = count,
                Page = page,
                PerPage = perPage,
                Pages = (int)Math.Ceiling(count / (double)perPage)
            };
        }

        public static string GenerateTransactionId(string prefix = "HMS")
        {
            var guid = Guid.NewGuid().ToString("N");
            var randomPart = guid.Substring(0, 8).ToUpper();
            return $"{prefix}{randomPart}";
        }
    }
}
