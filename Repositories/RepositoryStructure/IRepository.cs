using DDDHibernate.DI;

namespace DDDHibernate.Repositories.RepositoryStructure
{
    public interface IRepository<T>
    {
        IUnitOfWork UnitOfWork { get; }
        Task<T> GetAsync(Guid id, CancellationToken ct = default);
        IQueryable<T> GetAll();
        IQueryable<T> GetAll(ISpecification<T> spec);
        Task<T> InsertAsync(T entity, CancellationToken ct = default);
        Task<T> UpdateAsync(T entity, CancellationToken ct = default);
        Task<bool> DeleteAsync(T entity, CancellationToken ct = default);
    }
}