using DDDHibernate.DomainServices.DomainStructure;
using DDDHibernate.Models.Entities;
using DDDHibernate.Xtensions;

namespace DDDHibernate.DomainServices
{
    public class ObjectDomainService : DomainServiceBase<IEntityBase>
    {
        public ObjectDomainService()
        {
        }

        public ObjectDomainService(object domainService)
        {
            DomainService = domainService;
        }

        public object DomainService { get; set; }
        public IQueryable<IEntityBase> GetAllEntities()
        {
            var res = DomainService.InvokeMethod("GetAll");
            return res as IQueryable<IEntityBase>;
        }
    }
}
