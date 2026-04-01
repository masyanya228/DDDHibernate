using DDDHibernate.Xtensions;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Tool.hbm2ddl;

namespace DDDHibernate.Repositories.Implementations.Postgres
{
    public class PGSessionFactory : IPGSessionFactory
    {
        private readonly PGConnectionOptions _options;
        private ISessionFactory sessionFactory;

        public PGSessionFactory(PGConnectionOptions options)
        {
            _options = options;
        }

        public ISessionFactory SessionFactory
        {
            get
            {
                if (sessionFactory == null)
                    sessionFactory = CreateSessionFactory();

                return sessionFactory;
            }
            set => sessionFactory = value;
        }

        private ISessionFactory CreateSessionFactory()
        {
            PostgreSQLConfiguration postgreSQLConfiguration = PostgreSQLConfiguration.Standard
                .ConnectionString(c =>
                    c.Host(_options.Host)
                    .Port(_options.Port)
                    .Database(_options.Database)
                    .Username(_options.Username)
                    .Password(_options.Password));
            if (_options.ShowSQL)
                postgreSQLConfiguration.ShowSql();
            if (_options.FormatSQL)
                postgreSQLConfiguration.FormatSql();

            var db = Fluently
                .Configure()
                    .Database(
                        postgreSQLConfiguration
                        .Dialect<PostgreSQL82Dialect>());

            var mappings = typeof(INHMap).GetImplementations();
            foreach (var item in mappings)
            {
                db.Mappings(x => x.FluentMappings.Add(item));
            }

            return db.ExposeConfiguration(TreatConfiguration)
                .BuildSessionFactory();
        }

        private void TreatConfiguration(Configuration configuration)
        {
            Action<string> updateExport = x =>
            {
                using (var file = new FileStream(@"update.sql", FileMode.Append, FileAccess.Write))
                using (var sw = new StreamWriter(file))
                {
                    sw.Write(x);
                    sw.Close();
                }
            };
            var update = new SchemaUpdate(configuration);
            update.Execute(updateExport, true);
        }
    }
}
