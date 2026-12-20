using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Domain.Interface.ExternalService
{
    /// <summary>
    /// The class that gathers the methods for external requests to SC.SocialObserver Analytics.
    /// </summary>
    public interface ISCSocialObserverAnalyticsExternalService
    {
        /// <summary>
        /// The method for listing the Common Scrapers that exist in the SC.SocialObserver Analytics.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="CommonScraper"/> objects.</returns>
        Task<List<CommonScraper>> ListScrapersAsync();
        /// <summary>
        /// The method for Importing, in the SC.SocialObserver Analytics, the Common Scrapers from the SC.SocialObserver Scraper.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="CommonScraper"/> objects.</returns>
        Task<List<CommonScraper>> ImportScrapersAsync();
        /// <summary>
        /// The method for listing the Scraper Run Processes that exist in the SC.SocialObserver Analytics.
        /// </summary>
        /// <param name="scraperId"></param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRunProcess"/> objects.</returns>
        Task<List<ScraperRunProcess>> ListScraperRunProcessAsync(Guid scraperId);
        /// <summary>
        /// The method for importing the Scraper Run Processes, in the SC.SocialObserver Analytics, from the SC.SocialObserver Scraper.
        /// </summary>
        /// <param name="scraperId"></param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRunProcess"/> objects.</returns>
        Task<List<ScraperRunProcess>> ImportScraperRunProcessAsync(Guid scraperId);
        /// <summary>
        /// The method for importing the Instagram Grouped Profile Data, in SC.SocialObserver Analytics, from the SC.SocialObserver Scraper.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramGroupedData"/> objects.</returns>
        Task<List<InstagramGroupedData>> ImportInstagramGroupedProfileDataAsync();
        /// <summary>
        /// The method for importing the Instagram Grouped Post Data, in SC.SocialObserver Analytics, from the SC.SocialObserver Scraper.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramGroupedData"/> objects.</returns>
        Task<List<InstagramGroupedData>> ImportInstagramGroupedPostDataAsync();
        /// <summary>
        /// The method for processing the Instagram Index in SC.SocialObserver Analytics.
        /// </summary>
        /// <param name="date">The date to be processed.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramIndex"/> objects.</returns>
        Task<List<InstagramIndex>> ProcessIndexesByDateAsync(DateTimeOffset date);
    }
}
