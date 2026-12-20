using Microsoft.AspNetCore.Builder;
using SC.SocialObserver.BaseLibraries.Infrastructure.Initialization;
using SC.SocialObserver.Scheduler.Data.Internal.Context;

namespace SC.SocialObserver.Scheduler.Infrastructure.Initialization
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
            BaseDatabaseInitialization.MigrateContext<SCSocialObserverSchedulerContext>(applicationBuilder);
        }
    }
}
