using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Domain.Interface.Service
{
    /// <summary>
    /// The class for dealing with the business rules related to the Instagram Indexes processes.
    /// </summary>
    public interface IInstagramIndexService
    {
        /// <summary>
        /// The method for processing the Instagram Indexes by date.
        /// </summary>
        /// <param name="processDate">The date for the Indexes to be processed.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramIndex"/> object for the result of the process.</returns>
        Task<List<InstagramIndex>> ProcessByDateAsync(DateTimeOffset processDate);
        /// <summary>
        /// The method for listing the Instagram Indexes.
        /// </summary>
        /// <param name="processDate">The process date of the Instagram Indexes.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="InstagramIndex"/> objects for the result of the process.</returns>
        Task<List<InstagramIndex>> ListAsync(DateTimeOffset processDate);
        /// <summary>
        /// The call for the implementation of the IDisposable interface - disposing of the context.
        /// </summary>
        void Dispose();
    }
}
