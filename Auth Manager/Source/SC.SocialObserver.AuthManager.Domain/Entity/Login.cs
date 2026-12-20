using System;

namespace SC.SocialObserver.AuthManager.Domain.Entity
{
    /// <summary>
    /// The class that represents the application's logins.
    /// </summary>
    public class Login
    {
        /// <summary>
        /// The <see cref="Login"/>'s constructor.
        /// </summary>
        /// <param name="accessToken">The authenticated access token.</param>
        /// <param name="expires">The expiration date and time.</param>
        public Login(string accessToken, DateTimeOffset expires)
        {
            AccessToken = accessToken;
            Expires = expires;
        }

        /// <summary>
        /// The user's access token.
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// The date and time of the token's expiration.
        /// </summary>
        public DateTimeOffset Expires { get; set; }
    }
}
