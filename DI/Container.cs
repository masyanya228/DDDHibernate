using DDDHibernate.DomainServices;
using DDDHibernate.DomainServices.DomainStructure;
using DDDHibernate.Models.Entities;
using DDDHibernate.Repositories.RepositoryStructure;

namespace DDDHibernate.DI
{
    public class Container
    {
        internal static IServiceProvider _serviceProvider = null;
        private static IHttpContextAccessor _httpContextAccessor;

        public static bool IsReady { get => _serviceProvider is not null; }

        private static IServiceProvider CurrentProvider =>
            _httpContextAccessor?.HttpContext?.RequestServices
            ?? _serviceProvider;

        /// <summary>
        /// Configure ServiceActivator with full serviceProvider
        /// </summary>
        /// <param name="serviceProvider"></param>
        public static void Configure(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _httpContextAccessor = serviceProvider.GetService<IHttpContextAccessor>();
        }

        /// <summary>
        /// Create a scope where use this ServiceActivator
        /// </summary>
        /// <param name="serviceProvider"></param>
        /// <returns></returns>
        public static IServiceScope GetScope(IServiceProvider serviceProvider = null)
        {
            var provider = serviceProvider ?? _serviceProvider;
            return provider?
                .GetRequiredService<IServiceScopeFactory>()
                .CreateScope();
        }

        public static T Get<T>(string key = null)
        {
            if (key is null)
                return CurrentProvider.GetService<T>();
            else
                return CurrentProvider.GetKeyedService<T>(key);
        }

        public static object Get(Type type, string key = null)
        {
            if (key is null)
                return CurrentProvider.GetService(type);
            else
                return CurrentProvider.GetKeyedServices(type, key).First();
        }

        public static IRepository<T> GetRepository<T>(string key = null) where T : IEntityBase
        {
            return Get<IRepository<T>>(key);
        }

        public static IDomainService<T> GetDomainService<T>(string key = null) where T : IEntityBase
        {
            return Get<IDomainService<T>>(key);
        }

        public static object GetDomainService(Type type, string key = null)
        {
            var genericType = typeof(IDomainService<>).MakeGenericType(type);
            return Get(genericType, key);
        }

        public static ObjectDomainService GetObjectDomainService(Type type)
        {
            return new ObjectDomainService(GetDomainService(type));
        }
    }
}
