using SC.SocialObserver.Dashboard.Application.Model.Admin.View;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Dashboard.Application.Interface.AppService.Admin
{
    /// <summary>
    /// The class that gathers the methods for applying transformations' rules to objects related to the Importing' processes.
    /// </summary>
    public interface IImportAppService
    {
        /// <summary>
        /// The method for importing the Instagram Processed Data from SC.SocialObserver Analytics.
        /// </summary>
        /// <param name="processDate">The date of the processed data.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramProcessedDataViewModel"/> objects for the result of the process.</returns>
        Task<List<InstagramProcessedDataViewModel>> ImportInstagramProcessedDataAsync(DateTimeOffset processDate);
    }
}
