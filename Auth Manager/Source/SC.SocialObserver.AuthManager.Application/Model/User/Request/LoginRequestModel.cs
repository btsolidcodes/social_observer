namespace SC.SocialObserver.AuthManager.Application.Model.User.Request
{
    /// <summary>
    /// The class that represents the data request for the a user login.
    /// </summary>
    public class LoginRequestModel
    {
        /// <summary>
        /// The user's user name for login.
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// The user's password for login.
        /// </summary>
        public string Password { get; set; }
    }
}
