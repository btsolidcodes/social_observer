namespace SC.SocialObserver.Scheduler.Data.External.Settings
{
    /// <summary>
    /// The class that brings together the properties for the SC.SocialObserver Scraper API,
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
        /// The SC.SocialObserver Scraper endpoint for creating the Common Scrapers.
        /// </summary>
        public string EndpointCreateScraper { get; set; }
        /// <summary>
        /// The SC.SocialObserver Scraper endpoint for listing Scraper Runs.
        /// </summary>
        public string EndpointListScraperRun { get; set; }
        /// <summary>
        /// The SC.SocialObserver Scraper endpoint for listing Scraper Runs.
        /// </summary>
        public string EndpointCreateScraperRun { get; set; }
        /// <summary>
        /// The SC.SocialObserver Scraper endpoint for importing all of the Instagram Profile Datasets.
        /// </summary>
        public string EndpointImportAllInstagramProfileDataset { get; set; }
        /// <summary>
        /// The SC.SocialObserver Scraper endpoint for importing all of the Instagram Datasets.
        /// </summary>
        public string EndpointImportAllInstagramDataset { get; set; }
        /// <summary>
        /// The SC.SocialObserver Scraper endpoint for listing Common Scrapers from APIFY.
        /// </summary>
        public string EndpointListScraperFromApiFy { get; set; }
        /// <summary>
        /// The SC.SocialObserver Scraper endpoint for listing Scraper Runs from APIFY.
        /// </summary>
        public string EndpointListScraperRunFromApiFy { get; set; }
    }
}
