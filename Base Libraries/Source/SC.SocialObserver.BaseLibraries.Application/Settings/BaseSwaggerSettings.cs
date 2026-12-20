namespace SC.SocialObserver.BaseLibraries.Application.Settings
{
    /// <summary>
    /// The class that brings together the properties for Swagger configurations.
    /// </summary>
    public class BaseSwaggerSettings
    {
        /// <summary>
        /// The default Swagger Documents description for this application
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// The default name of Swagger documents for this application.
        /// </summary>
        public string DocumentName { get; set; }
        /// <summary>
        /// The flag to indicate example generation for the UI.
        /// </summary>
        public bool GenerateExampless { get; set; }
        /// <summary>
        /// The flag for creating XML objects from the application's XML documents.
        /// </summary>
        public bool GenerateXmlObjects { get; set; }
        /// <summary>
        /// The default Swagger Docs title for this application.
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// The flag to set route names as operation IDs.
        /// </summary>
        public bool UseRouteNameAsOperationIds { get; set; }
        /// <summary>
        /// The flag to set controller summaries as tag descriptions.
        /// </summary>
        public bool UseControllerSummaryAsTagDescription { get; set; }
        /// <summary>
        /// The flag to set controller summaries as descriptions.
        /// </summary>
        public bool UseXmlDocumentation { get; set; }
        /// <summary>
        /// The representation of the API explorer settings.
        /// </summary>
        public ApiExplorerSettings ApiExplorer { get; set; }
        /// <summary>
        /// The representation of authentication settings via Swagger.
        /// </summary>
        public OpenApiSecuritySchemeSettings OpenApiSecurityScheme { get; set; }
    }

    /// <summary>
    /// The class that gathers the properties for API explorer breakdown settings.
    /// </summary>
    public class ApiExplorerSettings
    {
        /// <summary>
        /// The pattern for grouping routes by name.
        /// </summary>
        public string GroupNameFormat { get; set; }
        /// <summary>
        /// The default versioning information replacement for routes.
        /// </summary>
        public string SubstitutionFormat { get; set; }
    }
    /// <summary>
    /// The class that brings together the properties for configuring details of the names/information of the authentication steps for Swagger.
    /// </summary>
    public class OpenApiSecuritySchemeSettings
    {
        /// <summary>
        /// The name of the header that will be used as the bearer of the authentication token.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The description of how authentication information via Swagger should be used.
        /// </summary>
        public string Description { get; set; }
    }
}
