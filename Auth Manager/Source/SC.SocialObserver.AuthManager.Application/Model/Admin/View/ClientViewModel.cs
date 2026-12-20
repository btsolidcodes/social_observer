using SC.SocialObserver.AuthManager.Application.Model.User.View;
using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Application.Model.Admin.View
{
    /// <summary>
    /// The class that holds the visualization properties for <see cref="Client"/> objects.
    /// </summary>
    public class ClientViewModel : CommonViewModel
    {
        /// <summary>
        /// The <see cref="ClientViewModel"/>'s constructor.
        /// </summary>
        /// <param name="dataModel">The data model <see cref="Client"/> object that is base for the view model <see cref="ClientViewModel"/>'s creation.</param>
        public ClientViewModel(Client dataModel) : base(dataModel.Id, dataModel.Status, dataModel.Created, dataModel.Modified)
        {
            Name = dataModel.Name;
        }

        /// <summary>
        /// The client's name.
        /// </summary>
        public string Name { get; set; }
    }
}
