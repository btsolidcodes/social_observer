namespace SC.SocialObserver.Scheduler.Data.External.Settings
{
    /// <summary>
    /// The class that brings together the properties for the SC.SocialObserver Analytics API,
    /// </summary>
    public class SCSocialObserverAnalyticsSettings
    {
        /// <summary>
        /// The SC.SocialObserver Analytics API Base URL.
        /// </summary>
        public string UrlBase { get; set; }
        /// <summary>
        /// The SC.SocialObserver Analytics endpoint for listing the Common Scrapers.
        /// </summary>
        public string EndpointListScraper { get; set; }
        /// <summary>
        /// The SC.SocialObserver Analytics endpoint for importing the Common Scrapers.
        /// </summary>
        public string EndpointImportScrapers { get; set; }
        /// <summary>
        /// The SC.SocialObserver Analytics endpoint for listing the Scraper Runs.
        /// </summary>
        public string EndpointListScraperRuns { get; set; }
        /// <summary>
        /// The SC.SocialObserver Analytics endpoint for importing the Scraper Runs.
        /// </summary>
        public string EndpointImportScraperRuns { get; set; }
        /// <summary>
        /// The SC.SocialObserver Analytics endpoint for importing the Instagram Profile Data.
        /// </summary>
        public string EndpointImportInstagramProfileData { get; set; }
        /// <summary>
        /// The SC.SocialObserver Analytics endpoint for importing the Instagram Data.
        /// </summary>
        public string EndpointImportInstagramData { get; set; }
        /// <summary>
        /// The SC.SocialObserver Analytics endpoint for processing the Instagram Indexes by date.
        /// </summary>
        public string EndpointProcessInstagramIndexByDate { get; set; }
    }
}
