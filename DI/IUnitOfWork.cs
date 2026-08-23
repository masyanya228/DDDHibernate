using DDDHibernate.Models.Entities;

namespace DDDHibernate.DI
{
    public interface IUnitOfWork : IDisposable
    {
        NHibernate.ISession Session { get; }
        void Commit(Account account = default);
        void Rollback();
    }
}
