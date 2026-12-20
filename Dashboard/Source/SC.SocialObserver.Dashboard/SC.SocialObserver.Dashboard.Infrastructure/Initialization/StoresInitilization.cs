using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using SC.SocialObserver.Dashboard.Data.Internal.Context;
using SC.SocialObserver.Dashboard.Domain.Entity;
using SC.SocialObserver.Dashboard.Domain.Store;
using System.Collections.Generic;

namespace SC.SocialObserver.Dashboard.Infrastructure.Initialization
{
    /// <summary>
    /// The static class for starting the cache of the application.
    /// </summary>
    public static class StoresInitilization
    {
        /// <summary>
        /// The static method of initially inserting required records into the application's cache.
        /// </summary>
        /// <param name="applicationBuilder">The <see cref="IApplicationBuilder"/> interface surface of the application builder for distributed access across other services/classes.</param>
        public static void SeedCache(this IApplicationBuilder applicationBuilder)
        {
            using IServiceScope scope = applicationBuilder.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope();

            SCSocialObserverDashboardContext context = scope.ServiceProvider.GetRequiredService<SCSocialObserverDashboardContext>();

            List<InstagramProcessedData> instagramProcessedData = [.. context.InstagramProcessedData];

            RegisterInstagramProcessedDataStore(instagramProcessedData, scope);

            scope.Dispose();
        }

        /// <summary>
        /// The method that registers the database items in the cache memory.
        /// </summary>
        /// <param name="items">The items that will be registered in the cache memory.</param>
        /// <param name="scope">The <see cref="IServiceScope"/> for retrieving the registered service of the cache memory.</param>
        private static void RegisterInstagramProcessedDataStore(List<InstagramProcessedData> items, IServiceScope scope)
        {
            scope.ServiceProvider.GetRequiredService<InstagramProcessedDataStore>().InstagramProcessedData = items;
        }
    }
}
