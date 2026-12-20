using SC.SocialObserver.Dashboard.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Dashboard.Domain.Interface.ExternalService
{
    /// <summary>
    /// The class that gathers the methods for external requests to SC.SocialObserver Analytics.
    /// </summary>
    public interface ISCSocialObserverAnalyticsExternalService
    {
        /// <summary>
        /// The method for listing the Instagram Processed Data from SC.SocialObserver Analytics.
        /// </summary>
        /// <param name="processDate">The date of the processed data.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramProcessedData"/> for the result of the process.</returns>
        Task<List<InstagramProcessedData>> ListInstagramProcessedDataAsync(DateTimeOffset processDate);
    }
}
