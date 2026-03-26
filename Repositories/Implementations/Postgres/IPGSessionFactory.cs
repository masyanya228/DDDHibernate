using NHibernate;

namespace DDDHibernate.Repositories.Implementations.Postgres
{
    public interface IPGSessionFactory
    {
        ISessionFactory SessionFactory { get; set; }
    }
}