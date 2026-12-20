using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Domain.Entity
{
    /// <summary>
    /// The class that holds the properties of the <see cref="CommonScraper"/> and their process state.
    /// </summary>
    public class CommonScraperProcess : BaseCommon
    {
        /// <summary>
        /// The title of the Common Scraper.
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// The name of the Common Scraper.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The navigation property of the Runs that this Scraper Process owns.
        /// </summary>
        public virtual List<ScraperRunProcess> Runs { get; set; }
    }
}
