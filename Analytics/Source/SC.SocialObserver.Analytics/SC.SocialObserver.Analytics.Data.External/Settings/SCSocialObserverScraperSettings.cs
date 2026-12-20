namespace SC.SocialObserver.Analytics.Data.External.Settings
{
    /// <summary>
    /// The class that brings together the properties for the SC.SocialObserver Scraper APIs,
    /// </summary>
    public class SCSocialObserverScraperSettings
    {
        /// <summary>
        /// The SC.SocialObserver Scraper API Base URL.
        /// </summary>
        public string UrlBase { get; set; }
        /// <summary>
        /// The SC.SocialObserver Scraper endpoint for listing the Common Scrapers.
        /// </summary>
        public string EndpointListScraper { get; set; }
        /// <summary>
        /// The SC.SocialObserver Scraper endpoint for listing Scraper Runs.
        /// </summary>
        public string EndpointListScraperRun { get; set; }
        /// <summary>
        /// The SC.SocialObserver Scraper endpoint for listing the Instagram Profile Dataset.
        /// </summary>
        public string EndpointListInstagramProfileDataset { get; set; }
        /// <summary>
        /// The SC.SocialObserver Scraper endpoint for listing the Instagram Dataset.
        /// </summary>
        public string EndpointListInstagramDataset { get; set; }
    }
}
