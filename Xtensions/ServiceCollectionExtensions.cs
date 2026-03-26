using DDDHibernate.DI;
using DDDHibernate.DomainServices.DomainStructure;
using DDDHibernate.Repositories.Implementations;
using DDDHibernate.Repositories.Implementations.Postgres;
using DDDHibernate.Repositories.RepositoryStructure;

namespace DDDHibernate.Xtensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDDDHibernate(
            this IServiceCollection services,
            IConfiguration configuration,
            string sectionName = "Postgres")
        {
            services.AddSingleton(typeof(IRepository<>), typeof(PGRepository<>));
            services.AddSingleton(typeof(IDomainService<>), typeof(DefaultDomainService<>));
            
            var options = configuration
                .GetSection(sectionName)
                .Get<PGConnectionOptions>();
            services.AddSingleton(options);

            services.AddSingleton<IPGSessionFactory, PGSessionFactory>();


            return services;
        }

        public static void UseDDDHibernate(this WebApplication app)
        {
            Container.Configure(app.Services);
        }
    }
}
