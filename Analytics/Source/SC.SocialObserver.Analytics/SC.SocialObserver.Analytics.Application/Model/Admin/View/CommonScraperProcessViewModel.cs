using SC.SocialObserver.Analytics.Application.Model.User;
using SC.SocialObserver.BaseLibraries.Domain.Entity;

namespace SC.SocialObserver.Analytics.Application.Model.Admin.View
{
    /// <summary>
    /// The class that gathers the <see cref="CommonScraperProcess"/> visualization properties.
    /// </summary>
    public class CommonScraperProcessViewModel : CommonViewModel
    {
        /// <summary>
        /// The <see cref="CommonScraperProcessViewModel"/>'s constructor
        /// </summary>
        /// <param name="dataModel">The data model <see cref="CommonScraperProcess"/> object that is base for the view model <see cref="CommonScraperProcessViewModel"/>'s creation.</param>
        public CommonScraperProcessViewModel(CommonScraperProcess dataModel) : base(dataModel.Id, dataModel.Status, dataModel.Created, dataModel.Modified)
        {
            Title = dataModel.Title;
            Name = dataModel.Name;
        }

        /// <summary>
        /// The title of the Common Scraper.
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// The name of the Common Scraper.
        /// </summary>
        public string Name { get; set; }
    }
}
