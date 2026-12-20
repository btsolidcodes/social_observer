using System;

namespace SC.SocialObserver.AuthManager.Application.Model.Admin.Request
{
    /// <summary>
    /// The class that holds the required properties for creating a <see cref="User"/> object.
    /// </summary>
    public class CreateUserRequestModel
    {
        /// <summary>
        /// The user's e-mail.
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// The user's display name.
        /// </summary>
        public string DisplayName { get; set; }
        /// <summary>
        /// The user's phone number.
        /// </summary>
        public string PhoneNumber { get; set; }
        /// <summary>
        /// The user's role [1: Support, 2: Admin, 3: User].
        /// </summary>
        public int Role { get; set; }
        /// <summary>
        /// The id of the application that owns this user.
        /// </summary>
        public Guid ApplicationId { get; set; }
    }
}
