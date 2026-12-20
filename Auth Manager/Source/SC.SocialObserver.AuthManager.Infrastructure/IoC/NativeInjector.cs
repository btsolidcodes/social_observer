using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SC.SocialObserver.AuthManager.Application.AppService.Admin;
using SC.SocialObserver.AuthManager.Application.AppService.User;
using SC.SocialObserver.AuthManager.Application.Settings;
using SC.SocialObserver.AuthManager.Application.Validator.Admin;
using SC.SocialObserver.AuthManager.Application.Validator.User;
using SC.SocialObserver.AuthManager.Data.Internal.Context;
using SC.SocialObserver.AuthManager.Data.Internal.Repository;
using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Interface.Context;
using SC.SocialObserver.AuthManager.Domain.Service;
using SC.SocialObserver.AuthManager.Domain.Utils;
using SC.SocialObserver.BaseLibraries.Application.Settings;
using SC.SocialObserver.BaseLibraries.Data.Internal.Repository;
using SC.SocialObserver.BaseLibraries.Data.Internal.Settings;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using SC.SocialObserver.BaseLibraries.Infrastructure.IoC;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SC.SocialObserver.AuthManager.Infrastructure.IoC
{
    /// <summary>
    /// The static class for registering the services, contexts, and settings that the application will access via Dependency Injection.
    /// </summary>
    public static class NativeInjector
    {
        private const string SCSocialObserverIMContextName = "SCSocialObserverAuthManagerContext";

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
                typeof(BaseUsersSettings)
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
                serviceCollection.AddDbContext<SCSocialObserverAuthManagerContext>(options => options.UseLazyLoadingProxies().UseMySql(contextSettings.ConnectionStrings.FirstOrDefault(x => x.ContextName == SCSocialObserverIMContextName).ConnectionStringMySQL, MariaDbServerVersion.LatestSupportedServerVersion));
            else if (contextSettings.ConnectionStrings.FirstOrDefault().DatabaseType == 1)
                serviceCollection.AddDbContext<SCSocialObserverAuthManagerContext>(options => options.UseLazyLoadingProxies().UseSqlServer(contextSettings.ConnectionStrings.FirstOrDefault(x => x.ContextName == SCSocialObserverIMContextName).ConnectionStringSQLServer), ServiceLifetime.Scoped);

            serviceCollection.AddScoped<ISCSocialObserverAuthManagerContext, SCSocialObserverAuthManagerContext>();
            serviceCollection.AddScoped<IBaseUnitOfWork, BaseUnitOfWork<SCSocialObserverAuthManagerContext>>();

            //Configuring the identity options.
            serviceCollection.Configure<IdentityOptions>(options =>
            {
                // Password settings.
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredUniqueChars = 3;
                options.Password.RequiredLength = 6;

                // Lockout settings.
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(60);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User settings.
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+*";
                options.User.RequireUniqueEmail = true;
            });

            //Adding the Identity services, tools, and configurations to the dbContext implementation.
            serviceCollection.AddIdentity<User, Domain.Entity.Role>().AddEntityFrameworkStores<SCSocialObserverAuthManagerContext>().AddDefaultTokenProviders();
        }

        /// <summary>
        /// The static method for registering the application's dependency injection of the services.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        public static void RegisterServices(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped(typeof(CommonService));

            List<Type> servicesTypes =
                [
                    typeof(AccountAppService),
                    typeof(AccountService),

                    typeof(ApplicationAppService),
                    typeof(ApplicationService),
                    typeof(ApplicationRepository),

                    typeof(ClientAppService),
                    typeof(ClientService),
                    typeof(ClientRepository),

                    typeof(UserAppService),
                    typeof(UserService),
                    typeof(UserRepository),

                    typeof(IdentityService),

                    typeof(CreateApplicationValidator),
                    typeof(CreateClientValidator),
                    typeof(CreateUserValidator),
                    typeof(CreateUserValidator),
                    typeof(ListApplicationValidator),
                    typeof(ListClientValidator),
                    typeof(ListUserValidator),
                    typeof(LoginValidator),
                    typeof(UpdateApplicationValidator),
                    typeof(UpdateClientValidator),
                    typeof(UpdateUserValidator)
                ];

            BaseNativeInjector.RegisterServices(serviceCollection, servicesTypes);
        }
    }
}
