using SC.SocialObserver.AuthManager.Application.Model.User.View;

namespace SC.SocialObserver.AuthManager.Application.Model.Admin.View
{
    /// <summary>
    /// The class that holds the visualization properties for <see cref="Domain.Entity.Application"/> objects.
    /// </summary>
    public class ApplicationViewModel : CommonViewModel
    {
        /// <summary>
        /// The <see cref="ApplicationViewModel"/>'s constructor.
        /// </summary>
        /// <param name="dataModel">The data model <see cref="Domain.Entity.Application"/> object that is base for the view model <see cref="ApplicationViewModel"/>'s creation.</param>
        public ApplicationViewModel(Domain.Entity.Application dataModel) : base(dataModel.Id, dataModel.Status, dataModel.Created, dataModel.Modified)
        {
            Name = dataModel.Name;
            Client = new ClientViewModel(dataModel.Client);
        }

        /// <summary>
        /// The client-application's name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The navigation property of the client that owns this application.
        /// </summary>
        public virtual ClientViewModel Client { get; set; }
    }
}
