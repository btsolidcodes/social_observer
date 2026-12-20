using SC.SocialObserver.Analytics.Application.Model.Admin.View;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Application.Interface.AppService.Admin
{
    /// <summary>
    /// The class that gathers the methods for applying transformations' rules to objects related to the Instagram Grouped Data processes.
    /// </summary>
    public interface IInstagramGroupedDataAppService
    {
        /// <summary>
        /// The method for importing Instagram Profiles from the Scraper database, filtering them by user name, full name, and status.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramProfileViewModel"/> objects for the result of the process.</returns>
        Task<List<InstagramProfileViewModel>> ImportInstagramProfilesDataAsync();
        /// <summary>
        /// The endpoint for importing all of the Instagram Data for the Instagram Profiles that were already imported.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramGroupedDataViewModel"/> objects for the result of the process.</returns>
        Task<List<InstagramGroupedDataViewModel>> ImportInstagramDataAsync();
        /// <summary>
        /// The method for listing the most recent Instagram Grouped Data filtered by full name, profile name, and status.
        /// </summary>
        /// <param name="fullName"></param>
        /// <param name="profileName"></param>
        /// <param name="status">The items' status id.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramGroupedDataViewModel"/> objects for the result of the process.</returns>
        Task<List<InstagramGroupedDataViewModel>> ListAsync(string fullName, string profileName, int? status);
    }
}
