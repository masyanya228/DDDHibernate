using DDDHibernate.DI;
using DDDHibernate.Models.Entities;
using DDDHibernate.Repositories.RepositoryStructure;
using DDDHibernate.Xtensions;
using NHibernate.Linq;

namespace DDDHibernate.Repositories.Implementations
{
    public class PGRepository<T> : RepositoryBase<T> where T : IEntityBase
    {
        
        public override IUnitOfWork UnitOfWork { get; }

        public PGRepository(IUnitOfWork uow)
        {
            UnitOfWork = uow;
        }

        public override IQueryable<T> GetAll() => UnitOfWork.Session.Query<T>().ExcludeDeleted();

        public override IQueryable<T> GetAll(ISpecification<T> spec)
        {
            var query = UnitOfWork.Session.Query<T>()
                .Where(spec.Criteria);

            foreach (var include in spec.Includes)
                query = query.Fetch(include);

            return query;
        }

        public override IQueryable<T> GetAllIncludingDeleted() => UnitOfWork.Session.Query<T>();

        public override async Task<T> GetAsync(Guid id, CancellationToken ct = default)
        {
            return await UnitOfWork.Session.GetAsync<T>(id, ct);
        }

        public override async Task<T> InsertAsync(T entity, CancellationToken ct = default)
        {
            await UnitOfWork.Session.SaveAsync(entity, ct);
            return entity;
        }

        public override async Task<T> UpdateAsync(T entity, CancellationToken ct = default)
        {
            await UnitOfWork.Session.SaveOrUpdateAsync(entity, ct);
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

        public async Task<bool> HardDeleteAsync(T entity, CancellationToken ct = default)
        {
            await UnitOfWork.Session.DeleteAsync(entity, ct);
            return true;
        }
    }
}