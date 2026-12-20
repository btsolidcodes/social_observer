using System;

namespace SC.SocialObserver.Scheduler.Data.External.Settings
{
    /// <summary>
    /// The class that brings together the properties for the SC.SocialObserver Auth Manager API,
    /// </summary>
    public class SCSocialObserverAuthManagerSettings
    {
        /// <summary>
        /// The SC.SocialObserver Auth Manager API Base URL.
        /// </summary>
        public string UrlBase { get; set; }
        /// <summary>
        /// The SC.SocialObserver Auth Manager endpoint for retrieving an Access Token.
        /// </summary>
        public string UrlEndpointAccountLogin { get; set; }
        /// <summary>
        /// The SC.SocialObserver Auth Manager registered UserName.
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// The SC.SocialObserver Auth Manager registered Password.
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// The SC.SocialObserver Auth Manager retrieved Access Token.
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        /// The date and time when the Access Token expires.
        /// </summary>
        public DateTime Expires { get; set; }
    }
}
