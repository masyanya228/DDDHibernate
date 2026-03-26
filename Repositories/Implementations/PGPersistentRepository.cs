using DDDHibernate.Models.Entities;

namespace DDDHibernate.Repositories.Implementations
{
    public class PGDeletableRepository<T> : PGRepository<T> where T : IDeletableEntity, IEntityBase
    {
        public PGDeletableRepository()
        {

        }

        public override IQueryable<T> GetAll()
        {
            var session = SessionFactory.OpenSession();
            return session.Query<T>().Where(x => x.IsDeleted == false);
        }
    }
}