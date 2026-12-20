using SC.SocialObserver.AuthManager.Domain.Entity;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Domain.Interface.Service
{
    /// <summary>
    /// The class for dealing with the business rules related to the account processes.
    /// </summary>
    public interface IAccountService
    {
        /// <summary>
        /// The method for retrieving a user's access token.
        /// </summary>
        /// <param name="userName">The user's username.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>A <see cref="Login"/> object for the result of the process.</returns>
        Task<Login> LoginAsync(string userName, string password);
        /// <summary>
        /// The call for the implementation of the IDisposable interface - disposing of the context.
        /// </summary>
        void Dispose();
    }
}
