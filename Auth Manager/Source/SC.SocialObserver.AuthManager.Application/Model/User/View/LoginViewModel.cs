using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Application.Model.User.View
{
    /// <summary>
    /// The class that holds the visualization properties for Login objects.
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>
        /// The <see cref="LoginViewModel"/>'s constructor.
        /// </summary>
        /// <param name="dataModel">The data model <see cref="Login"/> object that is base for the view model <see cref="LoginViewModel"/>'s creation.</param>
        public LoginViewModel(Login dataModel)
        {
            AccessToken = dataModel.AccessToken;
            Expires = $"{dataModel.Expires.ToLocalTime()}";
        }

        /// <summary>
        /// The user's access token.
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// The date and time of the token's expiration.
        /// </summary>
        public string Expires { get; set; }
    }
}
