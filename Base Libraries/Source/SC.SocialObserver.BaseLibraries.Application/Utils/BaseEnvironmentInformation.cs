using System;

namespace SC.SocialObserver.BaseLibraries.Application.Utils
{
    /// <summary>
    /// The internal static class that holds the names of the environments.
    /// </summary>
    public static class BaseEnvironmentInformation
    {
        /// <summary>
        /// The name of the local environment. Using local configurations/settings.
        /// </summary>
        public static readonly string Local = "Local";
        /// <summary>
        /// The name of the local environment. Using development configurations/settings.
        /// </summary>
        public static readonly string LocalDevelopment = "Local-Development";
        /// <summary>
        /// The name of the development environment. Using development configurations/settings.
        /// </summary>
        public static readonly string DevelopmentEnvironment = "Development";
        /// <summary>
        /// The name of the staging environment. Using staging configurations/settings.
        /// </summary>
        public static readonly string StagingEnvironment = "Staging";
        /// <summary>
        /// The name of the production environment. Using production configurations/settings.
        /// </summary>
        public static readonly string ProductionEnvironment = "Production";

        /// <summary>
        /// The method for retrieving the name of the current environment.
        /// </summary>
        /// <returns>A <see cref="string"/> for the current environment name.</returns>
        public static string CurrentEnvironmentName()
        {
            try
            {
                return Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            }
            catch
            {
                return Local;
            }
        }
    }
}
