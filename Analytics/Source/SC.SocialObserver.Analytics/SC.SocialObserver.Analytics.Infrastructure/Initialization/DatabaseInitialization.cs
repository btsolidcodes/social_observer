using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using SC.SocialObserver.Analytics.Data.Internal.Context;
using SC.SocialObserver.BaseLibraries.Infrastructure.Initialization;

namespace SC.SocialObserver.Analytics.Infrastructure.Initialization
{
    /// <summary>
    /// The static class for starting the database initialization processes.
    /// </summary>
    public static class DatabaseInitialization
    {
        /// <summary>
        /// The static method that checks and runs the databases' migrations.
        /// </summary>
        /// <param name="applicationBuilder">The <see cref="IApplicationBuilder"/> interface surface of the application builder for distributed access across other services/classes.</param>
        public static void MigrateContexts(this IApplicationBuilder applicationBuilder)
        {
            BaseDatabaseInitialization.MigrateContext<SCSocialObserverAnalyticsContext>(applicationBuilder);
        }

        /// <summary>
        /// The static method of initially inserting required records into the database.
        /// </summary>
        /// <param name="applicationBuilder">The <see cref="IApplicationBuilder"/> interface surface of the application builder for distributed access across other services/classes.</param>
        public static void SeedDatabases(this IApplicationBuilder applicationBuilder)
        {
            using IServiceScope scope = applicationBuilder.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope();

            SCSocialObserverAnalyticsContext context = scope.ServiceProvider.GetRequiredService<SCSocialObserverAnalyticsContext>();

            context.SaveChanges();
        }
    }
}
