using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Domain.Interface.ExternalService
{
    /// <summary>
    /// The class that gathers the methods for external requests to SC.SocialObserver Scraper.
    /// </summary>
    public interface ISCSocialObserverScraperExternalService
    {
        /// <summary>
        /// The method for listing the Common Scrapers from SC.SocialObserver Scraper.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="CommonScraper"/> objects for the result of the process.</returns>
        Task<List<CommonScraper>> ListScrapersAsync();
        /// <summary>
        /// The method for listing Imported Scraper Runs for a given Scraper.
        /// </summary>
        /// <param name="scraperId">The scraper id to filter the Scraper Run.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRun"/> objects for the result of the process.</returns>
        Task<List<ScraperRun>> ListScraperRunsAsync(Guid scraperId);
        /// <summary>
        /// The method for listing the Instagram Profile Scraper Dataset from SC.SocialObserver Scraper.
        /// </summary>
        /// <param name="runId">The id of the run to which the dataset item belongs to.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramProfileScraperDataset"/> objects for the result of the process.</returns>
        Task<List<InstagramProfileScraperDataset>> ListAllInstagramProfilesDataAsync(Guid runId);
        /// <summary>
        /// The method for listing the Instagram Scraper Dataset from SC.SocialObserver Scraper.
        /// </summary>
        /// <param name="run">The run to which the dataset item belongs to.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramScraperDataset"/> objects for the result of the process.</returns>
        Task<List<InstagramScraperDataset>> ListAllInstagramDataAsync(ScraperRunProcess run);
    }
}
