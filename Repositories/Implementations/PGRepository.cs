using DDDHibernate.DI;
using DDDHibernate.Models.Entities;
using DDDHibernate.Repositories.RepositoryStructure;
using DDDHibernate.Xtensions;
using NHibernate.Linq;

namespace DDDHibernate.Repositories.Implementations
{
    public class PGRepository<T> : RepositoryBase<T> where T : IEntityBase
    {
        protected readonly IUnitOfWork _uow;

        public PGRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public override IQueryable<T> GetAll() => _uow.Session.Query<T>().ExcludeDeleted();

        public override IQueryable<T> GetAll(ISpecification<T> spec)
        {
            var query = _uow.Session.Query<T>()
                .Where(spec.Criteria);

            foreach (var include in spec.Includes)
                query = query.Fetch(include);

            return query;
        }

        public override IQueryable<T> GetAllIncludingDeleted() => _uow.Session.Query<T>();

        public override async Task<T> GetAsync(Guid id, CancellationToken ct = default)
        {
            return await _uow.Session.GetAsync<T>(id, ct);
        }

        public override async Task<T> InsertAsync(T entity, CancellationToken ct = default)
        {
            await _uow.Session.SaveAsync(entity, ct);
            return entity;
        }

        public override async Task<T> UpdateAsync(T entity, CancellationToken ct = default)
        {
            await _uow.Session.SaveOrUpdateAsync(entity, ct);
            return entity;
        }

        public override async Task<bool> DeleteAsync(T entity, CancellationToken ct = default)
        {
            if (entity is IDeletableEntity deletable)
            {
                deletable.IsDeleted = true;
                deletable.DeletedStamp = DateTime.UtcNow;
                await UpdateAsync(entity, ct);
                return true;
            }

            return await HardDeleteAsync(entity, ct);
        }

        private async Task<bool> HardDeleteAsync(T entity, CancellationToken ct = default)
        {
            await _uow.Session.DeleteAsync(entity, ct);
            return true;
        }
    }
}