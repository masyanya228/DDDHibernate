using DDDHibernate.Models.Entities;
using DDDHibernate.Repositories.RepositoryStructure;

namespace DDDHibernate.DomainServices.DomainStructure
{
    public interface IDomainService<T> where T : IEntityBase
    {
        IRepository<T> Repository { get; }
        IQueryable<T> GetAll();
        IQueryable<T> GetAll(ISpecification<T> spec);
        Task<Result<T>> GetAsync(Guid id, CancellationToken ct = default);
        Task<Result<T>> SaveAsync(T entity, CancellationToken ct = default);
        Task<Result<bool>> DeleteAsync(T entity, CancellationToken ct = default);
        Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default);
    }
}