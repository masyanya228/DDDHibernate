using DDDHibernate.Models.Entities;

namespace DDDHibernate.DomainServices.DomainStructure
{
    public class DefaultDomainService<T> : DomainServiceBase<T> where T : IEntityBase
    {
    }
}
