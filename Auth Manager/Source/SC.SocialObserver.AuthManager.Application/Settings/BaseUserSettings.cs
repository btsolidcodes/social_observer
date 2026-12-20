using SC.SocialObserver.AuthManager.Domain.Entity;
using System.Collections.Generic;

namespace SC.SocialObserver.AuthManager.Application.Settings
{
    /// <summary>
    /// The class that holds the properties of the applications' base users.
    /// </summary>
    public class BaseUsersSettings
    {
        /// <summary>
        /// The admin. users' list.
        /// </summary>
        public List<User> SupportUsers { get; set; }
    }
}
