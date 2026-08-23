using DDDHibernate.DI;
using DDDHibernate.Models.Entities;

namespace DDDHibernate.Repositories.Implementations
{
    public class PGDeletableRepository<T> : PGRepository<T> where T : IDeletableEntity, IEntityBase
    {
        public PGDeletableRepository(IUnitOfWork uow) : base(uow)
        {

        }

        public override IQueryable<T> GetAll()
        {
            return _uow.Session.Query<T>().Where(x => x.IsDeleted == false);
        }
    }
}