using SC.SocialObserver.Analytics.Application.Model.User;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;

namespace SC.SocialObserver.Analytics.Application.Model.Admin.View
{
    /// <summary>
    /// The class that gathers the <see cref="ScraperRunProcess"/> visualization properties.
    /// </summary>
    public class ScraperRunProcessViewModel : CommonViewModel
    {
        /// <summary>
        /// The <see cref="ScraperRunProcessViewModel"/>'s constructor.
        /// </summary>
        /// <param name="dataModel">The data model <see cref="CommonScraperProcess"/> object that is base for the view model <see cref="CommonScraperProcessViewModel"/>'s creation.</param>
        public ScraperRunProcessViewModel(ScraperRunProcess dataModel) : base(dataModel.Id, dataModel.Status, dataModel.Created, dataModel.Modified)
        {
            Imported = dataModel.Imported;
            Processed = dataModel.Processed;
            Timestamp = dataModel.Timestamp;
        }

        /// <summary>
        /// The flag indicating if the Scraper Run was already imported.
        /// </summary>
        public bool Imported { get; set; }
        /// <summary>
        /// The flag indicating if the Scraper Run was already processed.
        /// </summary>
        public bool Processed { get; set; }
        /// <summary>
        /// The date and time when the run was collected.
        /// </summary>
        public DateTimeOffset Timestamp { get; set; }
    }
}
