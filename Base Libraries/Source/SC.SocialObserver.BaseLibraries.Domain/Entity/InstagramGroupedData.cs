using System;
using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Domain.Entity
{
    /// <summary>
    /// The class that represents the Instagram Scraper and Instagram Profile Scraper data in a grouped manner.
    /// </summary>
    public class InstagramGroupedData : BaseCommon
    {
        /// <summary>
        /// The name of the gov. department.
        /// </summary>
        public string FullName { get; set; }
        /// <summary>
        /// The name of the Instagram Profile.
        /// </summary>
        public string ProfileName { get; set; }
        /// <summary>
        /// The url from where the data was collected.
        /// </summary>
        public string InputUrl { get; set; }
        /// <summary>
        /// The amount of followers that the profile has.
        /// </summary>
        public int Followers { get; set; }
        /// <summary>
        /// The amount of likes the profile has.
        /// </summary>
        public int Likes { get; set; }
        /// <summary>
        /// The amount of comments the profile has.
        /// </summary>
        public int Comments { get; set; }
        /// <summary>
        /// The amount of play hits the profile has.
        /// </summary>
        public int Play { get; set; }
        /// <summary>
        /// The amount of posts the profile has.
        /// </summary>
        public int Posts { get; set; }
        /// <summary>
        /// The date and time when the profile information was collected.
        /// </summary>
        public DateTimeOffset Timestamp { get; set; }
        /// <summary>
        /// The starting date for the collected data.
        /// </summary>
        public DateTime Start { get; set; }
        /// <summary>
        /// The ending date for the collected data.
        /// </summary>
        public DateTime End { get; set; }
        /// <summary>
        /// The interval that is considered for the collection of date.
        /// </summary>
        public int Interval => (End - Start).Days;
        /// <summary>
        /// The id of the Scraper Run Process that owns this Instagram Grouped Data (data comes from Instagram Profiles).
        /// </summary>
        public Guid InstagramProfileRunId { get; set; }
        /// <summary>
        /// The id of the Scraper Run Process that owns this Instagram Grouped Data (data comes from Instagram)
        /// </summary>
        public Guid? InstagramRunId { get; set; }
        /// <summary>
        /// The navigation property of the Scraper Run Process that owns this Instagram Grouped Data (data comes from Instagram Profiles).
        /// </summary>
        public virtual ScraperRunProcess InstagramProfileRun { get; set; }
        /// <summary>
        /// The navigation property of the Scraper Run Process that owns this Instagram Grouped Data (data comes from Instagram).
        /// </summary>
        public virtual ScraperRunProcess InstagramRun { get; set; }
        /// <summary>
        /// The navigation property of the Instagram Indexes that this Instagram Grouped Data owns.
        /// </summary>
        public virtual List<InstagramIndex> InstagramIndexes { get; set; }
    }
}
