using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Domain.Interface.Service
{
    /// <summary>
    /// The class for dealing with the business rules related to the Common Structures processes.
    /// </summary>
    public interface ICommonStructureService
    {
        /// <summary>
        /// The method for importing the active scrapers.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="CommonScraperProcess"/> for the result of the process.</returns>
        Task<List<CommonScraperProcess>> ImportScrapersAsync();
        /// <summary>
        /// The method for listing the imported Common Scraper Process objects.
        /// </summary>
        /// <param name="title">The title of the scraper (or part of it).</param>
        /// <param name="name">The name of the scraper (or part of it).</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="CommonScraperProcess"/> objects for the result of the process.</returns>
        Task<List<CommonScraperProcess>> ListScrapersAsync(string title, string name);
        /// <summary>
        /// The method for importing the Scraper Runs for a given Common Scraper.
        /// </summary>
        /// <param name="scraperId">The scraper id.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRunProcess"/> objects for the result of the process.</returns>
        Task<List<ScraperRunProcess>> ImportScraperRunsAsync(Guid scraperId);
        /// <summary>
        /// The method for listing the Scraper Runs for a given Common Scraper.
        /// </summary>
        /// <param name="scraperId">The scraper id.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRunProcess"/> for the result of the process.</returns>
        Task<List<ScraperRunProcess>> ListScraperRunsAsync(Guid scraperId);
        /// <summary>
        /// The call for the implementation of the IDisposable interface - disposing of the context.
        /// </summary>
        void Dispose();
    }
}
