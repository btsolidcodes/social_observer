using SC.SocialObserver.AuthManager.Application.Model.User.Request;
using SC.SocialObserver.AuthManager.Application.Model.User.View;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Application.Interface.AppService.User
{
    /// <summary>
    /// The class that gathers the methods for applying transformations' rules to objects related to accounts' processes.
    /// </summary>
    public interface IAccountAppService
    {
        /// <summary>
        /// The method for retrieving a user's access token.
        /// </summary>
        /// <param name="requestModel">The payload containing the user information for login.</param>
        /// <returns>A <see cref="LoginViewModel"/> for the result of the process.</returns>
        Task<LoginViewModel> LoginAsync(LoginRequestModel requestModel);
    }
}
