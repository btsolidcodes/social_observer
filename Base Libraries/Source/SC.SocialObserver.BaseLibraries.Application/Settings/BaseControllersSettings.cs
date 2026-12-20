using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Application.Settings
{
    /// <summary>
    /// The class that brings together the properties for Controllers configurations.
    /// </summary>
    public class BaseControllersSettings
    {
        /// <summary>
        /// The default Controllers' Supported Cultures for the application.
        /// </summary>
        public List<string> SupportedCultures { get; set; }
    }
}
