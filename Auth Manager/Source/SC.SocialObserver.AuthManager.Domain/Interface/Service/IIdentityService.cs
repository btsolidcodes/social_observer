using SC.SocialObserver.AuthManager.Domain.Entity;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Domain.Interface.Service
{
    /// <summary>
    /// The class that gathers business rules for the Identity processes.
    /// </summary>
    public interface IIdentityService
    {
        /// <summary>
        /// The method for creating a new user object.
        /// </summary>
        /// <param name="dataModel">The model containing the information for the creation process.</param>
        /// <param name="role">The user's role.</param>
        /// <returns>A <see cref="User"/> for the result of the process.</returns>
        Task<User> CreateUserAsync(User dataModel, int role);
        /// <summary>
        /// The method for retrieving a user's access token.
        /// </summary>
        /// <param name="userName">The user's username.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>A <see cref="Login"/> object for the result of the process.</returns>
        Task<Login> LoginAsync(string userName, string password);
    }
}
