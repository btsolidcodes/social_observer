using SC.SocialObserver.Dashboard.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Dashboard.Domain.Interface.Service
{
    /// <summary>
    /// The class for dealing with the business rules related to the Instagram Processed Data processes.
    /// </summary>
    public interface IInstagramProcessedDataService
    {
        /// <summary>
        /// The method for listing the Instagram Processed Data filtered by full name, profile name, interval, and/or processed date.
        /// </summary>
        /// <param name="fullName">The full name of the profiler's owner.</param>
        /// <param name="profileName">The profile name.</param>
        /// <param name="interval">The interval of the data that will be listed.</param>
        /// <param name="processedDate">The date of the processed data.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramProcessedData"/> objects for the result of the process.</returns>
        Task<List<InstagramProcessedData>> ListAsync(string fullName, string profileName, int? interval, DateTimeOffset? processedDate);
        /// <summary>
        /// The call for the implementation of the IDisposable interface - disposing of the context.
        /// </summary>
        void Dispose();
    }
}
