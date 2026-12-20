using SC.SocialObserver.Analytics.Application.Model.Admin.View;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Application.Interface.AppService.Admin
{
    /// <summary>
    /// The class that gathers the methods for applying transformations' rules to objects related to the Instagram Indexes' processes.
    /// </summary>
    public interface IInstagramIndexAppService
    {
        /// <summary>
        /// The method for processing the Instagram Indexes by date.
        /// </summary>
        /// <param name="processDate">The date for the Indexes to be processed.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramIndexViewModel"/> objects for the result of the process.</returns>
        Task<List<InstagramIndexViewModel>> ProcessByDateAsync(DateTimeOffset processDate);
        /// <summary>
        /// The method for listing the Instagram Indexes.
        /// </summary>
        /// <param name="processDate">The process date of the Instagram Indexes.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramIndexViewModel"/> objects for the result of the process.</returns>
        Task<List<InstagramIndexViewModel>> ListAsync(DateTimeOffset processDate);
    }
}
