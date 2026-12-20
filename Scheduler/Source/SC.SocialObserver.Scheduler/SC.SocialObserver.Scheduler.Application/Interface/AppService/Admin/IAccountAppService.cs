using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Application.Interface.AppService.Admin
{
    /// <summary>
    /// The class that gathers the methods for applying transformations' rules to objects related to the Account' processes.
    /// </summary>
    public interface IAccountAppService
    {
        /// <summary>
        /// The method for performing the user's login.
        /// </summary>
        /// <param name="userName">The user's username.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item>
        /// <description><see langword="True"/> if the login is successful;</description>
        /// </item>
        /// <item>
        /// <description><see langword="False"/> if the login fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        Task<bool> PerformLoginAsync(string userName, string password);
    }
}
