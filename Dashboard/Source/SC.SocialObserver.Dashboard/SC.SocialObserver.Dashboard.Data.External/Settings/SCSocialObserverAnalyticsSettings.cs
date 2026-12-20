namespace SC.SocialObserver.Dashboard.Data.External.Settings
{
    /// <summary>
    /// The class that brings together the properties for the SC.SocialObserver Analytics APIs,
    /// </summary>
    public class SCSocialObserverAnalyticsSettings
    {
        /// <summary>
        /// The SC.SocialObserver Analytics API Base URL.
        /// </summary>
        public string UrlBase { get; set; }
        /// <summary>
        /// The SC.SocialObserver Analytics endpoint for listing the Instagram Indexes.
        /// </summary>
        public string EndpointListInstagramIndexes { get; set; }
    }
}
