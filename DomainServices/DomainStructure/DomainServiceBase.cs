using DDDHibernate.Models.Entities;
using DDDHibernate.Repositories.RepositoryStructure;

namespace DDDHibernate.DomainServices.DomainStructure
{
    public class DomainServiceBase<T> : IDomainService<T> where T : IEntityBase
    {
        public virtual IRepository<T> Repository { get; set; }

        public DomainServiceBase(IRepository<T> repository)
        {
            Repository = repository;
        }

        protected virtual void OnBeforeGet(Guid id) { }
        protected virtual void OnAfterGet(T entity) { }

        protected virtual IQueryable<T> OnBeforeGetAll(IQueryable<T> query) => query;
        protected virtual void OnAfterGetAll(IList<T> result) { }

        protected virtual void OnBeforeSave(T entity) { }
        protected virtual void OnAfterSave(T entity) { }

        protected virtual void OnBeforeDelete(T entity) { }
        protected virtual void OnAfterDelete(T entity) { }

        public virtual IQueryable<T> GetAll()
        {
            var query = OnBeforeGetAll(Repository.GetAll());

            return new InterceptableQueryable<T>(
                query,
                onBefore: _ => { },
                onAfter: OnAfterGetAll
            );
        }

        public virtual IQueryable<T> GetAll(ISpecification<T> spec)
        {
            var query = OnBeforeGetAll(Repository.GetAll(spec));

            return new InterceptableQueryable<T>(
                query,
                onBefore: _ => { },
                onAfter: OnAfterGetAll
            );
        }

        public virtual async Task<Result<T>> GetAsync(Guid id, CancellationToken ct = default)
        {
            OnBeforeGet(id);
            var entity = await Repository.GetAsync(id, ct);
            var result = entity is null
                ? Result<T>.NotFound()
                : Result<T>.Ok(entity);
            if (result.IsSuccess)
                OnAfterGet(result.Value);
            return result;
        }

        public virtual async Task<Result<T>> SaveAsync(T entity, CancellationToken ct = default)
        {
            OnBeforeSave(entity);
            try
            {
                var saved = entity.Id != Guid.Empty
                    ? await Repository.UpdateAsync(entity, ct)
                    : await Repository.InsertAsync(entity, ct);
                OnAfterSave(saved);
                return Result<T>.Ok(saved);
            }
            catch (Exception ex)
            {
                return Result<T>.Fail(ex.Message);
            }
        }

        public virtual async Task<Result<bool>> DeleteAsync(T entity, CancellationToken ct = default)
        {
            OnBeforeDelete(entity);
            try
            {
                var success = await Repository.DeleteAsync(entity, ct);
                OnAfterDelete(entity);
                return Result<bool>.Ok(success);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail(ex.Message);
            }
        }

        public virtual async Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var getResult = await GetAsync(id, ct);

            if (!getResult.IsSuccess)
                return Result<bool>.NotFound();

            return await DeleteAsync(getResult.Value, ct);
        }
    }
}
