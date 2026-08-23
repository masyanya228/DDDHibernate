using DDDHibernate.DI;
using DDDHibernate.Models.Entities;
using NHibernate.Linq;

namespace DDDHibernate.Repositories.RepositoryStructure
{
    public abstract class RepositoryBase<T> : IRepository<T>
        where T : IEntityBase
    {
        public abstract IUnitOfWork UnitOfWork { get; }
        public abstract Task<T> GetAsync(Guid id, CancellationToken ct = default);
        public abstract IQueryable<T> GetAll();

        public virtual IQueryable<T> GetAll(ISpecification<T> spec)
        {
            var query = GetAll().Where(spec.Criteria);
            return spec.Includes
                .Aggregate(query, (current, include) => current.Fetch(include));
        }
        public abstract IQueryable<T> GetAllIncludingDeleted();
        public abstract Task<T> InsertAsync(T entity, CancellationToken ct = default);
        public abstract Task<T> UpdateAsync(T entity, CancellationToken ct = default);
        public abstract Task<bool> DeleteAsync(T entity, CancellationToken ct = default);
        public virtual async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await GetAsync(id, ct);
            if (entity is null) return false;
            return await DeleteAsync(entity, ct);
        }
    }
}