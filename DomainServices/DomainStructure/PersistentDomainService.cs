using DDDHibernate.Models.Entities;
using DDDHibernate.Repositories.RepositoryStructure;

namespace DDDHibernate.DomainServices.DomainStructure
{
    public abstract class DeletableDomainService<T> : DomainServiceBase<T> where T : IDeletableEntity, IEntityBase
    {
        protected DeletableDomainService(IRepository<T> repository) : base(repository)
        {
        }

        public override IQueryable<T> GetAll()
        {
            return Repository.GetAll().Where(x => !x.IsDeleted);
        }
    }
}
