using Newtonsoft.Json.Linq;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Domain.Interface.ExternalService
{
    /// <summary>
    /// The class that gathers the methods for external requests to SC.SocialObserver Scraper.
    /// </summary>
    public interface ISCSocialObserverScraperExternalService
    {
        /// <summary>
        /// The method for listing the Common Scrapers.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="CommonScraper"/> objects for the result of the process.</returns>
        Task<List<CommonScraper>> ListScrapersAsync();
        /// <summary>
        /// The method for listing the Scraper Runs.
        /// </summary>
        /// <param name="scraperId">The data id of the Scraper.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRun"/> objects for the result of the process.</returns>
        Task<List<ScraperRun>> ListScraperRunsAsync(Guid scraperId);
        /// <summary>
        /// The method for Importing all of the Instagram Profile Data for the available Scraper Runs.
        /// </summary>
        /// <param name="scraperId">The id of the Scraper that will have it's data imported.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRun"/> objects for the result of the process.</returns>
        Task<List<ScraperRun>> ImportAllInstagramProfileDataAsync(Guid scraperId);
        /// <summary>
        /// The method for Importing all of the Instagram Data for the available Scraper Runs.
        /// </summary>
        /// <param name="scraperId">The id of the Scraper that will have it's data imported.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRun"/> objects for the result of the process.</returns>
        Task<List<ScraperRun>> ImportAllInstagramDataAsync(Guid scraperId);
        /// <summary>
        /// The method for listing Common Scrapers from APIFY.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="CommonScraper"/> objects.</returns>
        Task<List<CommonScraper>> ListInstagramScrapersFromApiFyAsync();
        /// <summary>
        /// The method for creating Instagram Scrapers in SC.SocialObserver Scraper.
        /// </summary>
        /// <param name="jScraper">The object containing the Scrapers to be created.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="CommonScraper"/> for the result of the process.</returns>
        Task<List<CommonScraper>> CreateInstagramScrapersAsync(JObject jScraper);
        /// <summary>
        /// The method for listing Scraper Runs from APIFY.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRun"/> objects.</returns>
        Task<List<ScraperRun>> ListScraperRunsFromApiFYAsync(string dataId);
        /// <summary>
        /// The method for creating Instagram Scrapers Runs in SC.SocialObserver Scraper.
        /// </summary>
        /// <param name="jScraperRun">The object containing the Scrapers Runs to be created.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRun"/> for the result of the process.</returns>
        Task<List<ScraperRun>> CreateInstagramScraperRunsAsync(JObject jScraperRun);
    }
}
