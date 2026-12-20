using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Serialization;
using SC.SocialObserver.BaseLibraries.Application.Settings;
using SC.SocialObserver.BaseLibraries.Service.Filter;
using SC.SocialObserver.BaseLibraries.Service.Utils;
using System.Globalization;

namespace SC.SocialObserver.BaseLibraries.Service.Extension
{
    /// <summary>
    /// The static extension class for setting and configuring the Controllers behaviors.
    /// </summary>
    public static class BaseControllerExtension
    {
        /// <summary>
        /// The static method for configuring the controllers' behaviors.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        public static void ConfigureControllers(this IServiceCollection serviceCollection)
        {
            //Retrieving the Controllers' Settings.
            BaseControllersSettings controllersSettings = serviceCollection.BuildServiceProvider().GetRequiredService<BaseControllersSettings>();

            serviceCollection
            //Adding the controllers' settings.
            .AddControllers(configuration =>
            {
                //When using middleware routing, it is not recommended to use it 'here' as well.
                configuration.EnableEndpointRouting = false;
                //Configuring a common request filter.
                configuration.Filters.Add(new BaseCultureFilter([.. controllersSettings.SupportedCultures]));
                //Configuring the errors to be treated by a unique filtering class.
                configuration.Filters.Add(typeof(BaseExceptionTraceFilter));
            })
            //Adding the configuration for binding errors.
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context => new ConflictObjectResult(new BaseErrorResponse(context));
            })
            //Adding the JSON settings for the controllers' binding rules.
            .AddNewtonsoftJson(configuration =>
            {
                //Setting the default contract resolver for the converstion between objects and the json strings.
                configuration.SerializerSettings.ContractResolver = new DefaultContractResolver();
                //Including the default values for the serializations' processes.
                configuration.SerializerSettings.DefaultValueHandling = Newtonsoft.Json.DefaultValueHandling.Include;
                //Including the null values for the serializations' processes.
                configuration.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Include;
                //For serialized objects, as strings, this sets the indentation as the default format.
                configuration.SerializerSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
                //This sets the JSON serializer settings culture.
                configuration.SerializerSettings.Culture = new CultureInfo("pt-BR");
                //This sets the default date format string.
                configuration.SerializerSettings.DateFormatString = "yyyy-MM-ddTHH:mm:ssz";
                //This sets the time zone handling to local (Brazil): -03:00 hours.
                configuration.SerializerSettings.DateTimeZoneHandling = Newtonsoft.Json.DateTimeZoneHandling.Local;
            });
        }
    }
}
