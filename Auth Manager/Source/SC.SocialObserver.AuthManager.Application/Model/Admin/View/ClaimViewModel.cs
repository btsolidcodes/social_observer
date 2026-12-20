using SC.SocialObserver.AuthManager.Application.Model.User.View;
using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Application.Model.Admin.View
{
    /// <summary>
    /// The class that holds the visualization properties for <see cref="UserClaim"/> objects.
    /// </summary>
    public class ClaimViewModel : CommonViewModel
    {
        /// <summary>
        /// The <see cref="ClaimViewModel"/>'s constructor.
        /// </summary>
        /// <param name="dataModel">The data model <see cref="Domain.Entity.User"/> object that is base for the view model <see cref="ClaimViewModel"/>'s creation.</param>
        public ClaimViewModel(UserClaim dataModel) : base(dataModel.Id, dataModel.Status, dataModel.Created, dataModel.Modified)
        {
            Type = dataModel.ClaimType;
            Value = dataModel.ClaimValue;
        }

        /// <summary>
        /// The claim type.
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// The claim value.
        /// </summary>
        public string Value { get; set; }
    }
}
