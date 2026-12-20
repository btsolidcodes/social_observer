using System;
using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Domain.Entity
{
    /// <summary>
    /// The class representing the application's scrapers' runs.
    /// </summary>
    public class ScraperRun : BaseCommon
    {
        /// <summary>
        /// The <see cref="ScraperRun"/>'s default constructor.
        /// </summary>
        public ScraperRun() { }

        /// <summary>
        /// The <see cref="ScraperRun"/>'s constructor for creating an <see cref="ScraperRun"/> object.
        /// </summary>
        /// <param name="dataId">The run's APIFY internal id.</param>
        /// <param name="dataStatus">The run's APIFY internal status.</param>
        /// <param name="datasetId">The id of the dataset to where the run data was saved.</param>
        /// <param name="startedAt">The date and time when the run started.</param>
        /// <param name="finishedAt">The date and time when the run finished.</param>
        /// <param name="scraperId">The id of the Scraper that owns this Run.</param>
        public ScraperRun(string dataId, string dataStatus, string datasetId, DateTimeOffset startedAt, DateTimeOffset finishedAt, Guid scraperId) : base(true)
        {
            DataId = dataId;
            DataStatus = dataStatus;
            DatasetId = datasetId;
            StartedAt = startedAt;
            FinishedAt = finishedAt;
            ScraperId = scraperId;
        }

        /// <summary>
        /// The run's APIFY internal id.
        /// </summary>
        public string DataId { get; set; }
        /// <summary>
        /// The run's APIFY internal status.
        /// </summary>
        public string DataStatus { get; set; }
        /// <summary>
        /// The id of the dataset to where the run data was saved.
        /// </summary>
        public string DatasetId { get; set; }
        /// <summary>
        /// The date and time when the run started.
        /// </summary>
        public DateTimeOffset StartedAt { get; set; }
        /// <summary>
        /// The date and time when the run finished.
        /// </summary>
        public DateTimeOffset FinishedAt { get; set; }
        /// <summary>
        /// The flag that indicates if a Run was imported.
        /// </summary>
        public bool Imported { get; set; }
        /// <summary>
        /// The description of a possible error while importing a Run.
        /// </summary>
        public string ImportingError { get; set; }

        /// <summary>
        /// The id of the Scraper that owns this Run.
        /// </summary>
        public Guid ScraperId { get; set; }

        /// <summary>
        /// The navigation property of the Scraper that owns this Run.
        /// </summary>
        public virtual CommonScraper Scraper { get; set; }

        /// <summary>
        /// The navigation property of the Instagram Profiles that belongs to this Run.
        /// </summary>
        public virtual List<InstagramProfileScraperDataset> InstagramProfiles { get; set; }
        /// <summary>
        /// The navigation property of the Instagram Posts that belongs to this Run.
        /// </summary>
        public virtual List<InstagramScraperDataset> InstagramPosts { get; set; }
    }
}
