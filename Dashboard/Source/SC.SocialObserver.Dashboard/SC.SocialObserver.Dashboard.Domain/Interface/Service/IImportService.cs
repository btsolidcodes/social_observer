using SC.SocialObserver.Dashboard.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Dashboard.Domain.Interface.Service
{
    /// <summary>
    /// The class for dealing with the business rules related to the Importing processes.
    /// </summary>
    public interface IImportService
    {
        /// <summary>
        /// The method for importing the Instagram Processed Data from SC.SocialObserver Analytics.
        /// </summary>
        /// <param name="processDate">The date of the processed data.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramProcessedData"/> objects for the result of the process.</returns>
        Task<List<InstagramProcessedData>> ImportInstagramProcessedDataAsync(DateTimeOffset processDate);
        /// <summary>
        /// The call for the implementation of the IDisposable interface - disposing of the context.
        /// </summary>
        void Dispose();
    }
}
