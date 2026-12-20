using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Application.Settings
{
    /// <summary>
    /// The class that brings together the properties for CORS configurations.
    /// </summary>
    public class BaseCorsPolicySettings
    {
        /// <summary>
        /// The name of the CORS policy.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The list of allowed origins for this policy.
        /// </summary>
        public List<string> Origins { get; set; }
        /// <summary>
        /// The list of allowed methods for this policy.
        /// </summary>
        public List<string> Methods { get; set; }
        /// <summary>
        /// The list of allowed headers for this policy.
        /// </summary>
        public List<string> Headers { get; set; }
    }
}
