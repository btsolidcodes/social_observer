using System;
using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Domain.Entity
{
    /// <summary>
    /// The class representing the application's scrapers.
    /// </summary>
    public class CommonScraper : BaseCommon
    {
        /// <summary>
        /// The <see cref="CommonScraper"/>'s default/empty constructor.
        /// </summary>
        public CommonScraper() { }

        /// <summary>
        /// The <see cref="CommonScraper"/>'s constructor for creating an <see cref="CommonScraper"/> object.
        /// </summary>
        /// <param name="dataId">The scraper's data id.</param>
        /// <param name="title">The scraper's title.</param>
        /// <param name="description">The scraper's description.</param>
        /// <param name="name">The scraper's name.</param>
        /// <param name="createdAt">The date and time when the scraper was created.</param>
        /// <param name="modifiedAt">The date and time when the scraper was modified.</param>
        public CommonScraper(string dataId, string title, string description, string name, DateTimeOffset createdAt, DateTimeOffset? modifiedAt) : base(true)
        {
            DataId = dataId;
            Title = title;
            Description = description;
            Name = name;
            CreatedAt = createdAt;
            ModifiedAt = modifiedAt;
        }

        /// <summary>
        /// The scraper's APIFY internal id.
        /// </summary>
        public string DataId { get; set; }
        /// <summary>
        /// The actor's (version of the scraper) title.
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// The scraper's description.
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// The scraper's default name.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The date and time when the actor was created in APIFY.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }
        /// <summary>
        /// The date and time when the actor was modified in APIFY.
        /// </summary>
        public DateTimeOffset? ModifiedAt { get; set; }

        /// <summary>
        /// The navigation property of the Runs that this Scraper owns.
        /// </summary>
        public virtual List<ScraperRun> Runs { get; set; }
    }
}
