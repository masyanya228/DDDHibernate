using DDDHibernate.Models.Entities;
using DDDHibernate.Repositories.RepositoryStructure;
using NHibernate.Linq;
using System.Linq.Expressions;

namespace DDDHibernate.Xtensions
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> ExcludeDeleted<T>(this IQueryable<T> query)
        {
            if (!typeof(IDeletableEntity).IsAssignableFrom(typeof(T)))
                return query;

            var parameter = Expression.Parameter(typeof(T));

            // Без Convert — берём свойство напрямую с типа T
            var property = Expression.Property(parameter, nameof(IDeletableEntity.IsDeleted));
            var condition = Expression.Equal(property, Expression.Constant(false));
            var lambda = Expression.Lambda<Func<T, bool>>(condition, parameter);

            return query.Where(lambda);
        }

        public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
            this IQueryable<T> query,
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            var total = await query.CountAsync(ct);
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<T>(items, total, page, pageSize);
        }
    }
}
