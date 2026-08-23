using DDDHibernate.DomainServices.DomainStructure;
using DDDHibernate.Models.Entities;
using DDDHibernate.Xtensions;

namespace DDDHibernate.DomainServices
{
    public class ObjectDomainService
    {
        private readonly object _domainService;
        private readonly Type _entityType;

        public ObjectDomainService(object domainService)
        {
            _domainService = domainService;
            _entityType = domainService.GetType()
                .GetInterfaces()
                .First(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IDomainService<>))
                .GetGenericArguments()[0];
        }

        public IQueryable GetAll()
        {
            return (IQueryable)_domainService.InvokeMethod("GetAll");
        }

        public async Task<Result<object>> GetAsync(Guid id, CancellationToken ct = default)
        {
            var task = (Task)_domainService.InvokeMethod("GetAsync", new object[] { id, ct });
            await task;

            // Task<Result<T>> → Result<object>
            var result = (dynamic)task;
            if (!result.Result.IsSuccess)
                return result.Result.IsNotFound
                    ? Result<object>.NotFound()
                    : Result<object>.Fail(result.Result.Error);

            return Result<object>.Ok(result.Result.Value);
        }

        public async Task<Result<object>> SaveAsync(object entity, CancellationToken ct = default)
        {
            var task = (Task)_domainService.InvokeMethod("SaveAsync", new object[] { entity, ct });
            await task;

            var result = (dynamic)task;
            if (!result.Result.IsSuccess)
                return Result<object>.Fail(result.Result.Error);

            return Result<object>.Ok(result.Result.Value);
        }

        public async Task<Result<bool>> DeleteAsync(object entity, CancellationToken ct = default)
        {
            var task = (Task)_domainService.InvokeMethod("DeleteAsync", new object[] { entity, ct });
            await task;

            var result = (dynamic)task;
            if (!result.Result.IsSuccess)
                return result.Result.IsNotFound
                    ? Result<bool>.NotFound()
                    : Result<bool>.Fail(result.Result.Error);

            return Result<bool>.Ok(result.Result.Value);
        }

        public async Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var task = (Task)_domainService.InvokeMethod("DeleteAsync", new object[] { id, ct });
            await task;

            var result = (dynamic)task;
            if (!result.Result.IsSuccess)
                return result.Result.IsNotFound
                    ? Result<bool>.NotFound()
                    : Result<bool>.Fail(result.Result.Error);

            return Result<bool>.Ok(result.Result.Value);
        }
    }
}
