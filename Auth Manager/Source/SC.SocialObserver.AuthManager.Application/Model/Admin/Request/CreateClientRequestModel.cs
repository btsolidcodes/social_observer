using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Application.Model.Admin.Request
{
    /// <summary>
    /// The class that holds the required properties for creating a <see cref="Client"/> object.
    /// </summary>
    public class CreateClientRequestModel
    {
        /// <summary>
        /// The client's name.
        /// </summary>
        public string Name { get; set; }
    }
}
