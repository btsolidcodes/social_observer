using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SC.SocialObserver.BaseLibraries.Application.Settings;
using SC.SocialObserver.BaseLibraries.Data.Internal.Repository;
using SC.SocialObserver.BaseLibraries.Data.Internal.Settings;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using SC.SocialObserver.BaseLibraries.Infrastructure.IoC;
using SC.SocialObserver.Dashboard.Application.AppService.Admin;
using SC.SocialObserver.Dashboard.Application.AppService.User;
using SC.SocialObserver.Dashboard.Application.Validator.User;
using SC.SocialObserver.Dashboard.Data.External.Service;
using SC.SocialObserver.Dashboard.Data.External.Settings;
using SC.SocialObserver.Dashboard.Data.Internal.Context;
using SC.SocialObserver.Dashboard.Data.Internal.Repository;
using SC.SocialObserver.Dashboard.Domain.Interface.Context;
using SC.SocialObserver.Dashboard.Domain.Service;
using SC.SocialObserver.Dashboard.Domain.Store;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SC.SocialObserver.Dashboard.Infrastructure.IoC
{
    /// <summary>
    /// The static class for registering the services, contexts, and settings that the application will access via Dependency Injection.
    /// </summary>
    public static class NativeInjector
    {
        private const string SCSocialObserverDashboardContextName = "SCSocialObserverDashboardContext";

        /// <summary>
        /// The static method for triggering commands to register services and properties for consumption by dependency injection.
        /// </summary>
        /// <param name="tupleServiceCollectionConfiguration">A <see cref="Tuple{T1, T2}"/> of service interface surfaces and application settings for distributed access across other services/classes.</param>
        /// <param name="hostEnvironment">A <see cref="IHostEnvironment"/> interface surface for distributed access across other services/classes.</param>
        public static void RegisterIoC(this (IServiceCollection, IConfiguration) tupleServiceCollectionConfiguration, IHostEnvironment hostEnvironment)
        {
            //This triggers the static settings' registration.
            RegisterSettings(tupleServiceCollectionConfiguration.Item1, tupleServiceCollectionConfiguration.Item2, hostEnvironment);

            //This triggers the common cross cutting classes registration.
            RegisterCrossCutting(tupleServiceCollectionConfiguration.Item1);

            //This triggers the context classes registration.
            RegisterContexts(tupleServiceCollectionConfiguration.Item1);

            //This triggers the services registration.
            RegisterServices(tupleServiceCollectionConfiguration.Item1);

            //This triggers the stores registration.
            RegisterStores(tupleServiceCollectionConfiguration.Item1);
        }

        /// <summary>
        /// The static method for registering the application's static settings.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        /// <param name="configuration">The <see cref="IConfiguration"/> interface surface of host settings for distributed access across other services/classes.</param>
        /// <param name="hostEnvironment">A <see cref="IHostEnvironment"/> interface surface for distributed access across other services/classes.</param>
        internal static void RegisterSettings(IServiceCollection serviceCollection, IConfiguration configuration, IHostEnvironment hostEnvironment)
        {
            List<Type> settingsTypes =
            [
                typeof(BaseAuthSettings),
                typeof(BaseContextSettings),
                typeof(BaseControllersSettings),
                typeof(BaseCorsPolicySettings),
                typeof(BaseSwaggerSettings),
                typeof(SCSocialObserverAnalyticsSettings),
            ];

            BaseNativeInjector.RegisterSettings(serviceCollection, configuration, settingsTypes, hostEnvironment, "");
        }

        /// <summary>
        /// The private static method for registering the Cross Cutting IoC.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        internal static void RegisterCrossCutting(IServiceCollection serviceCollection)
        {
            BaseNativeInjector.RegisterCommonCrossCutting(serviceCollection);

            serviceCollection.AddHttpContextAccessor();
        }

        /// <summary>
        /// The static method for registering the application's contexts.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        internal static void RegisterContexts(IServiceCollection serviceCollection)
        {
            //Retrieving the Context Settings.
            BaseContextSettings contextSettings = serviceCollection.BuildServiceProvider().GetRequiredService<BaseContextSettings>();

            if (contextSettings.ConnectionStrings.FirstOrDefault().DatabaseType == 0)
                serviceCollection.AddDbContext<SCSocialObserverDashboardContext>(options => options.UseLazyLoadingProxies().UseMySql(contextSettings.ConnectionStrings.FirstOrDefault(x => x.ContextName == SCSocialObserverDashboardContextName).ConnectionStringMySQL, MariaDbServerVersion.LatestSupportedServerVersion));
            else if (contextSettings.ConnectionStrings.FirstOrDefault().DatabaseType == 1)
                serviceCollection.AddDbContext<SCSocialObserverDashboardContext>(options => options.UseLazyLoadingProxies().UseSqlServer(contextSettings.ConnectionStrings.FirstOrDefault(x => x.ContextName == SCSocialObserverDashboardContextName).ConnectionStringSQLServer), ServiceLifetime.Scoped);

            serviceCollection.AddScoped<ISCSocialObserverDashboardContext, SCSocialObserverDashboardContext>();
            serviceCollection.AddScoped<IBaseUnitOfWork, BaseUnitOfWork<SCSocialObserverDashboardContext>>();
        }

        /// <summary>
        /// The static method for registering the application's dependency injection of the services.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        public static void RegisterServices(IServiceCollection serviceCollection)
        {
            List<Type> servicesTypes =
            [
                typeof(ImportAppService),
                typeof(ImportService),

                typeof(InstagramProcessedDataAppService),
                typeof(InstagramProcessedDataService),
                typeof(InstagramProcessedDataRepository),

                typeof(SCSocialObserverAnalyticsExternalService),

                typeof(ListInstagramProcessedDataValidator),
            ];

            BaseNativeInjector.RegisterServices(serviceCollection, servicesTypes);
        }

        /// <summary>
        /// The static method for registering the application's stores (cache memory).
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        public static void RegisterStores(IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<InstagramProcessedDataStore>();
        }
    }
}
