using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using SC.SocialObserver.BaseLibraries.Application.Settings;

namespace SC.SocialObserver.BaseLibraries.Service.Extension
{
    /// <summary>
    /// The static extension class for setting and configuring CORS Policy properties.
    /// </summary>
    public static class BaseCorsExtension
    {
        /// <summary>
        /// The static method for configuring the CORS Policy.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        public static string ConfigureCors(this IServiceCollection serviceCollection)
        {
            //Retrieving the CORS Policy Settings.
            BaseCorsPolicySettings corsPolicySettings = serviceCollection.BuildServiceProvider().GetRequiredService<BaseCorsPolicySettings>();

            //Creating the CORS Policy Builder for the conditional configuration.
            CorsPolicyBuilder corsPolicyBuilder = new();

            //This checks if the policy has any header configured.
            if (corsPolicySettings.Headers?.Count > 0)
                corsPolicyBuilder.WithHeaders(corsPolicySettings.Headers.ToArray());
            else
                corsPolicyBuilder.AllowAnyHeader();

            //This checks if the policy has any origin configured.
            if (corsPolicySettings.Origins?.Count > 0)
                corsPolicyBuilder.WithOrigins(corsPolicySettings.Origins.ToArray());
            else
                corsPolicyBuilder.AllowAnyOrigin();

            //This checks if the policy has any method configured.
            if (corsPolicySettings.Methods?.Count > 0)
                corsPolicyBuilder.WithMethods(corsPolicySettings.Methods.ToArray());
            else
                corsPolicyBuilder.AllowAnyMethod();

            //Adding the CORS configured policy.
            serviceCollection.AddCors(configuration =>
            {
                configuration.AddPolicy(corsPolicySettings.Name, corsPolicyBuilder.Build());
            });

            return corsPolicySettings.Name;
        }
    }
}
