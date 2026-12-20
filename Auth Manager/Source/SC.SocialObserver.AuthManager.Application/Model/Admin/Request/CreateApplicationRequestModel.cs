using System;

namespace SC.SocialObserver.AuthManager.Application.Model.Admin.Request
{
    /// <summary>
    /// The class that holds the required properties for creating a <see cref="Domain.Entity.Application"/> object.
    /// </summary>
    public class CreateApplicationRequestModel
    {
        /// <summary>
        /// The client-application's name.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The id of the client that owns this application.
        /// </summary>
        public Guid ClientId { get; set; }
    }
}
