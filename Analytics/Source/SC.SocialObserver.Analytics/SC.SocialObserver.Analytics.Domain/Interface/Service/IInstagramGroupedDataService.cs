using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Domain.Interface.Service
{
    /// <summary>
    /// The class for dealing with the business rules related to the Instagram Grouped Data processes.
    /// </summary>
    public interface IInstagramGroupedDataService
    {
        /// <summary>
        /// The method for importing Instagram Profiles from the Scraper database, filtering them by user name, full name, and status.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramProfileScraperDataset"/> objects for the result of the process.</returns>
        Task<List<InstagramProfileScraperDataset>> ImportInstagramProfilesDataAsync();
        /// <summary>
        /// The endpoint for importing all of the Instagram Data for the Instagram Profiles that were already imported.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramGroupedData"/> objects for the result of the process.</returns>
        Task<List<InstagramGroupedData>> ImportInstagramDataAsync();
        /// <summary>
        /// The method for listing the most recent Instagram Grouped Data filtered by full name, profile name, and status.
        /// </summary>
        /// <param name="fullName"></param>
        /// <param name="profileName"></param>
        /// <param name="status">The items' status id.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramGroupedData"/> objects for the result of the process.</returns>
        Task<List<InstagramGroupedData>> ListAsync(string fullName, string profileName, int? status);
        /// <summary>
        /// The call for the implementation of the IDisposable interface - disposing of the context.
        /// </summary>
        void Dispose();
    }
}
