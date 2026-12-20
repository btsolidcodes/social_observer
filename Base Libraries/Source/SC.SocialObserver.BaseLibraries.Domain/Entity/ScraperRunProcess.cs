using System;
using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Domain.Entity
{
    /// <summary>
    /// The class that holds the properties of the <see cref="ScraperRun"/> and their process state.
    /// </summary>
    public class ScraperRunProcess : BaseCommon
    {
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
        /// <summary>
        /// The id of the Scraper to which the Scraper Run belongs to.
        /// </summary>
        public Guid ScraperId { get; set; }
        /// <summary>
        /// The navigation property of the Scraper that ows this Run.
        /// </summary>
        public virtual CommonScraperProcess Scraper { get; set; }
        /// <summary>
        /// The navigation property of the list of Instagram Groupe Data that this Scraper Run Process owns (data comes from Instagram Profiles).
        /// </summary>
        public virtual List<InstagramGroupedData> InstagramProfileGroupedDatas { get; set; }
        /// <summary>
        /// The navigation property of the list of Instagram Groupe Data that this Scraper Run Process owns (data comes from Instagram).
        /// </summary>
        public virtual List<InstagramGroupedData> InstagramGroupedDatas { get; set; }
    }
}
