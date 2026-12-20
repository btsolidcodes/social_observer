using System;
using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Domain.Interface.ExternalService
{
    /// <summary>
    /// The class that gathers the methods for external requests to SC.SocialObserver Auth Manager.
    /// </summary>
    public interface ISCSocialObserverAuthManagerExternalService
    {
        /// <summary>
        /// The method for retrieving the access information (access token and expiration date and time).
        /// </summary>
        /// <param name="userName">The user's username.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>A <see cref="Tuple{T1, T2}"/> of <see cref="string"/> for the access token and <see cref="DateTime"/> for the expiration date and time, for the result of the process.</returns>
        Task<Tuple<string, DateTime>> LoginAsync(string userName, string password);
    }
}
