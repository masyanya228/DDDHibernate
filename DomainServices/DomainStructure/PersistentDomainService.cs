using DDDHibernate.Models.Entities;

namespace DDDHibernate.DomainServices.DomainStructure
{
    public abstract class DeletableDomainService<T> : DomainServiceBase<T> where T : IDeletableEntity, IEntityBase
    {
        public override IQueryable<T> GetAll()
        {
            return Repository.GetAll().Where(x => !x.IsDeleted);
        }
    }
}
