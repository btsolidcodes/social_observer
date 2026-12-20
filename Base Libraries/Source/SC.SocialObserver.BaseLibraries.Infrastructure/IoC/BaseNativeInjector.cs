using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json.Linq;
using SC.SocialObserver.BaseLibraries.Data.External.Client;
using SC.SocialObserver.BaseLibraries.Infrastructure.Common;
using System;
using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Infrastructure.IoC
{
    /// <summary>
    /// The static class for registering the services, contexts, and settings that the application will access via Dependency Injection.
    /// </summary>
    public static class BaseNativeInjector
    {
        /// <summary>
        /// The static method for registering the application's static settings.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        /// <param name="configuration">The <see cref="IConfiguration"/> interface surface of host settings for distributed access across other services/classes.</param>
        /// <param name="types">A <see cref="List{T}"/>of <see cref="Type"/> for the classes that will be registered for the application's settings.</param>
        /// <param name="hostEnvironment">A <see cref="IHostEnvironment"/> interface surface for distributed access across other services/classes.</param>
        /// <param name="environmentPrefix">A <see cref="string"/> set for the prefix of the current environment.</param>
        public static void RegisterSettings(IServiceCollection serviceCollection, IConfiguration configuration, List<Type> types, IHostEnvironment hostEnvironment, string environmentPrefix)
        {
            foreach (Type item in types)
            {
                object itemClass = Activator.CreateInstance(item);
                if (hostEnvironment.IsDevelopment() || hostEnvironment.IsProduction() || hostEnvironment.IsStaging())
                {
                    configuration.Bind(item.Name, itemClass);
                    serviceCollection.AddSingleton(item, itemClass);
                }
                else
                {
                    object currentSettings = JObject.Parse(configuration.GetSection($"{environmentPrefix}{item.Name}").Value.ToString());
                    serviceCollection.AddSingleton(item, currentSettings);
                }
            }
        }

        /// <summary>
        /// The static method for registering the common classes as Cross Cutting IoC.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        public static void RegisterCommonCrossCutting(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped(typeof(Lazy<>), typeof(BaseLazy<>));
            serviceCollection.AddHttpClient();
            serviceCollection.AddScoped(typeof(BaseClient));
        }

        /// <summary>
        /// The static method for registering the application's dependency injection of the services.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        /// <param name="types">A <see cref="List{T}"/>of <see cref="Type"/> for the classes that will be registered for the application's services.</param>
        public static void RegisterServices(IServiceCollection serviceCollection, List<Type> types)
        {
            foreach (var itemService in types)
            {
                var itemInterface = itemService.GetInterface($"I{itemService.Name}");
                serviceCollection.AddScoped(itemInterface, itemService);
            }
        }
    }
}
