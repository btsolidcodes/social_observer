using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SC.SocialObserver.BaseLibraries.Data.Internal.Repository;
using SC.SocialObserver.BaseLibraries.Data.Internal.Settings;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System.Linq;

namespace SC.SocialObserver.BaseLibraries.Infrastructure.Initialization
{
    /// <summary>
    /// The static class for running the database's initialization configurations and processes.
    /// </summary>
    public static class BaseDatabaseInitialization
    {
        /// <summary>
        /// The static method for registering the application's contexts.
        /// </summary>
        /// <typeparam name="TContext"> The context class type.</typeparam>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        /// <param name="contextName">The name of the current context.</param>
        public static void RegisterContext<TContext>(IServiceCollection serviceCollection, string contextName) where TContext : DbContext
        {
            //Retrieving the Context Settings.
            BaseContextSettings contextSettings = serviceCollection.BuildServiceProvider().GetRequiredService<BaseContextSettings>();

            //Registering the context.
            if (contextSettings.ConnectionStrings.FirstOrDefault().DatabaseType == 0)
                serviceCollection.AddDbContext<TContext>(options => options.UseLazyLoadingProxies().UseMySql(contextSettings.ConnectionStrings.FirstOrDefault(x => x.ContextName == contextName).ConnectionStringMySQL, MariaDbServerVersion.LatestSupportedServerVersion), ServiceLifetime.Scoped);
            else if (contextSettings.ConnectionStrings.FirstOrDefault().DatabaseType == 1)
                serviceCollection.AddDbContext<TContext>(options => options.UseLazyLoadingProxies().UseSqlServer(contextSettings.ConnectionStrings.FirstOrDefault(x => x.ContextName == contextName).ConnectionStringSQLServer), ServiceLifetime.Scoped);

            serviceCollection.AddScoped(typeof(IBaseUnitOfWork), typeof(BaseUnitOfWork<TContext>));
        }

        /// <summary>
        /// The static method that checks and runs the databases' migrations.
        /// </summary>
        /// <param name="applicationBuilder">The <see cref="IApplicationBuilder"/> interface surface of the application builder for distributed access across other services/classes.</param>
        public static void MigrateContext<TContext>(IApplicationBuilder applicationBuilder) where TContext : DbContext
        {
            //Creating the service scope for the data contexts and migrating the database only within this scope.
            using IServiceScope scope = applicationBuilder.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope();

            //Migrating the context database.
            scope.ServiceProvider.GetRequiredService<TContext>().Database.Migrate();

            //Disposing of the scope.
            scope.Dispose();
        }
    }
}
