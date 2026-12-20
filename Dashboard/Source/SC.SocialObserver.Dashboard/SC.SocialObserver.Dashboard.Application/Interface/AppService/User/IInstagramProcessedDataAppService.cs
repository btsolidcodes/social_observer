using SC.SocialObserver.Dashboard.Application.Model.Admin.View;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Dashboard.Application.Interface.AppService.User
{
    /// <summary>
    /// The class that gathers the methods for applying transformations' rules to objects related to the Instagram Processed Data processes.
    /// </summary>
    public interface IInstagramProcessedDataAppService
    {
        /// <summary>
        /// The method for listing the Instagram Processed Data filtered by full name, profile name, interval, and/or processed date.
        /// </summary>
        /// <param name="fullName">The full name of the profiler's owner.</param>
        /// <param name="profileName">The profile name.</param>
        /// <param name="interval">The interval of the data that will be listed.</param>
        /// <param name="processedDate">The date of the processed data.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramProcessedDataViewModel"/> objects for the result of the process.</returns>
        Task<List<InstagramProcessedDataViewModel>> ListAsync(string fullName, string profileName, int? interval, DateTimeOffset? processedDate);
    }
}
