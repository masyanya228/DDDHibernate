using DDDHibernate.Models.Entities;
using DDDHibernate.Repositories.Implementations.Postgres;
using NHibernate;

namespace DDDHibernate.DI
{
    public class NHibernateUnitOfWork : IUnitOfWork
    {
        private readonly ITransaction _transaction;
        private bool _disposed;

        public NHibernate.ISession Session { get; }

        public NHibernateUnitOfWork(IPGSessionFactory sessionFactory)
        {
            Session = sessionFactory.SessionFactory.OpenSession();
            _transaction = Session.BeginTransaction();
        }

        public void Commit(Account account = null)
        {
            foreach (var entry in Session.Statistics.EntityKeys)
            {
                if (Session.Get(entry.EntityName, entry.Identifier) is IAuditableEntity entity)
                {
                    if (entity.Id == default)
                    {
                        entity.TimeStamp = DateTime.UtcNow;
                        entity.CreatedBy = account;
                    }
                    entity.UpdatedAt = DateTime.UtcNow;
                    entity.UpdatedBy = account;
                }
            }
            _transaction.Commit();
        }

        public void Rollback()
        {
            if (_transaction.IsActive)
                _transaction.Rollback();
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _transaction?.Dispose();
                Session?.Dispose();
                _disposed = true;
            }
        }
    }
}
