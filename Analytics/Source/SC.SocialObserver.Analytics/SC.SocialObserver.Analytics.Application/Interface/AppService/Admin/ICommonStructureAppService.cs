using SC.SocialObserver.Analytics.Application.Model.Admin.View;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Application.Interface.AppService.Admin
{
    /// <summary>
    /// The class that gathers the methods for applying transformations' rules to objects related to the Common Structures' processes.
    /// </summary>
    public interface ICommonStructureAppService
    {
        /// <summary>
        /// The method for importing the active scrapers.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="CommonScraperProcessViewModel"/> for the result of the process.</returns>
        Task<List<CommonScraperProcessViewModel>> ImportScrapersAsync();
        /// <summary>
        /// The method for listing the imported Common Scraper Process objects.
        /// </summary>
        /// <param name="title">The title of the scraper (or part of it).</param>
        /// <param name="name">The name of the scraper (or part of it).</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="CommonScraperProcessViewModel"/> objects for the result of the process.</returns>
        Task<List<CommonScraperProcessViewModel>> ListScrapersAsync(string title, string name);
        /// <summary>
        /// The method for importing the Scraper Runs for a given Common Scraper.
        /// </summary>
        /// <param name="scraperId">The scraper id.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRunProcessViewModel"/> objects for the result of the process.</returns>
        Task<List<ScraperRunProcessViewModel>> ImportScraperRunsAsync(Guid scraperId);
        /// <summary>
        /// The method for listing the Scraper Runs for a given Common Scraper.
        /// </summary>
        /// <param name="scraperId">The scraper id.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRunProcessViewModel"/> for the result of the process.</returns>
        Task<List<ScraperRunProcessViewModel>> ListScraperRunsAsync(Guid scraperId);
    }
}
