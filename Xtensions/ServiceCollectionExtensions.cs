using DDDHibernate.DI;
using DDDHibernate.DomainServices;
using DDDHibernate.DomainServices.DomainStructure;
using DDDHibernate.Models.Entities;
using DDDHibernate.Repositories.Implementations;
using DDDHibernate.Repositories.Implementations.Postgres;
using DDDHibernate.Repositories.RepositoryStructure;
using NHibernate;
using Quartz;

namespace DDDHibernate.Xtensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDDDHibernate(
            this IServiceCollection services,
            IConfiguration configuration,
            string sectionName = "Postgres")
        {
            services.AddHttpContextAccessor();
            services.AddQuartz(q =>
            {
                q.UseMicrosoftDependencyInjectionJobFactory();
            });
            services.AddQuartzHostedService(opt =>
            {
                opt.WaitForJobsToComplete = true;
            });
            services.AddSingleton<IPGSessionFactory, PGSessionFactory>();
            services.AddScoped(typeof(IRepository<>), typeof(PGRepository<>));
            services.AddScoped<IUnitOfWork, NHibernateUnitOfWork>();
            services.AddScoped(typeof(IDomainService<>), typeof(DomainServiceBase<>));
            services.AddScoped<AccountRoleService>();
            services.AddSingleton<JonRegistrator>();

            var options = configuration
                .GetSection(sectionName)
                .Get<PGConnectionOptions>();
            services.AddSingleton(options??throw new Exception("В файле конфигурации отсутствует секция Postgres"));



            return services;
        }

        public static void UseDDDHibernate(this WebApplication app)
        {
            Container.Configure(app.Services);

            Container.Get<JonRegistrator>().RegisterAllJobs().GetAwaiter().GetResult();

            SeedDefaultDataAsync(app.Services).GetAwaiter().GetResult();

            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                    // Коммитим только если запрос прошёл без ошибок
                    if (context.Response.StatusCode < 400)
                    {
                        var uow = context.RequestServices.GetService<IUnitOfWork>();
                        uow?.Commit();
                    }
                }
                catch
                {
                    var uow = context.RequestServices.GetService<IUnitOfWork>();
                    uow?.Rollback();
                    throw;
                }
            });
        }

        private static async Task SeedDefaultDataAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;

            var uow = provider.GetRequiredService<IUnitOfWork>();
            var accountService = provider.GetRequiredService<IDomainService<Account>>();
            var roleService = provider.GetRequiredService<IDomainService<Role>>();
            var accountRoleService = provider.GetRequiredService<AccountRoleService>();

            try
            {
                if (accountService.GetAll().Any())
                    return;

                var adminRole = new Role { Name = "Admin" };
                var roleResult = await roleService.SaveAsync(adminRole);
                if (!roleResult.IsSuccess)
                    throw new Exception($"Failed to create admin role: {roleResult.Error}");

                var adminAccount = new Account
                {
                    Login = "admin",
                    Name = "Admin"
                };
                adminAccount.SetPass("admin");

                var accountResult = await accountService.SaveAsync(adminAccount);
                if (!accountResult.IsSuccess)
                    throw new Exception($"Failed to create admin account: {accountResult.Error}");

                var assignResult = await accountRoleService.AssignRoleAsync(
                    accountResult.Value,
                    roleResult.Value,
                    assignedBy: "system"
                );
                if (!assignResult.IsSuccess)
                    throw new Exception($"Failed to assign admin role: {assignResult.Error}");

                uow.Commit();
            }
            catch
            {
                uow.Rollback();
                throw;
            }
        }
    }
}
