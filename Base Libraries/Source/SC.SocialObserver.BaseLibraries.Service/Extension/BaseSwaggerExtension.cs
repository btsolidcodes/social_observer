using Asp.Versioning;
using Microsoft.Extensions.DependencyInjection;
using NSwag;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Security;
using SC.SocialObserver.BaseLibraries.Application.Settings;
using System.Linq;

namespace SC.SocialObserver.BaseLibraries.Service.Extension
{
    /// <summary>
    /// The static extension class for setting and configuring the Swagger properties.
    /// </summary>
    public static class BaseSwaggerExtension
    {
        /// <summary>
        /// The static method for configuring Swagger's features/properties.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        public static void ConfigureSwagger(this IServiceCollection serviceCollection)
        {
            //Retrieving the Swagger Settings.
            BaseSwaggerSettings swaggerSettings = serviceCollection.BuildServiceProvider().GetRequiredService<BaseSwaggerSettings>();

            //Configuring the Swagger's authentication scheme.
            OpenApiSecurityScheme openApiSecurityScheme = new()
            {
                Type = OpenApiSecuritySchemeType.ApiKey,
                In = OpenApiSecurityApiKeyLocation.Header,
                Name = swaggerSettings.OpenApiSecurityScheme.Name,
                Description = swaggerSettings.OpenApiSecurityScheme.Description
            };

            //Configuring the Swagger's culture scheme.
            OpenApiHeader cultureHeader = new()
            {
                Name = "Culture",
                Description = @"As culturas suportadas são en-US e pt-BR. Basta definir a caixa de texto com o valor da cultura selecionada.",
                Kind = OpenApiParameterKind.Header,
                IsRequired = true,
                Default = "pt-BR",
                Type = NJsonSchema.JsonObjectType.String
            };

            //Turning the API versioning option on.
            serviceCollection
            .AddApiVersioning(configuration =>
            {
                //Setting the reader for the URL segmentation and routing.
                configuration.ApiVersionReader = new UrlSegmentApiVersionReader();
                //Setting the default API version.
                configuration.DefaultApiVersion = new ApiVersion(1, 0);
                //Setting the default version as the default behavior.
                configuration.AssumeDefaultVersionWhenUnspecified = true;
                //Setting the header information for compatibility on.
                configuration.ReportApiVersions = true;
            })
            .AddApiExplorer(configuration =>
            {
                //Setting the default API version.
                configuration.DefaultApiVersion = new ApiVersion(1, 0);
                //Setting the API group name format.
                configuration.GroupNameFormat = swaggerSettings.ApiExplorer.GroupNameFormat;
                //Setting the API routes for the given group name.
                configuration.SubstitutionFormat = swaggerSettings.ApiExplorer.SubstitutionFormat;
                //Including the API version into the API routes.
                configuration.SubstituteApiVersionInUrl = true;
            });

            //Adding the v.1 Swagger document.
            serviceCollection.AddSwaggerDocument(configurations =>
            {
                configurations.Version = "1.0";
                configurations.OperationProcessors.Add(new OperationSecurityScopeProcessor("Token JWT"));
                configurations.AddSecurity("Token JWT", Enumerable.Empty<string>(), openApiSecurityScheme);
                configurations.OperationProcessors.Add(new OperationProcessor(context =>
                {
                    context.OperationDescription.Operation.Parameters.Add(cultureHeader);
                    return true;
                }));
                configurations.Title = swaggerSettings.Title;
                configurations.DocumentName = $"{swaggerSettings.DocumentName} - v. {configurations.Version}";
                configurations.Description = swaggerSettings.Description;
                configurations.ApiGroupNames = [$"{configurations.Version}"];
                configurations.UseRouteNameAsOperationId = swaggerSettings.UseRouteNameAsOperationIds;
                configurations.UseControllerSummaryAsTagDescription = swaggerSettings.UseControllerSummaryAsTagDescription;
                configurations.SchemaSettings.UseXmlDocumentation = swaggerSettings.UseXmlDocumentation;
                configurations.SchemaSettings.GenerateXmlObjects = swaggerSettings.GenerateXmlObjects;
                configurations.SchemaSettings.GenerateExamples = swaggerSettings.GenerateExampless;
            });
        }
    }
}
