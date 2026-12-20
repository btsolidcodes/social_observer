using System;

namespace SC.SocialObserver.AuthManager.Application.Model.Admin.Request
{
    /// <summary>
    /// The class that holds the required properties for updating a <see cref="Domain.Entity.User"/> object.
    /// </summary>
    public class UpdateUserRequestModel
    {
        /// <summary>
        /// The object's global unique identifier.
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// The user's display name.
        /// </summary>
        public string DisplayName { get; set; }
        /// <summary>
        /// The status of the object.
        /// </summary>
        public int Status { get; set; }
    }
}
