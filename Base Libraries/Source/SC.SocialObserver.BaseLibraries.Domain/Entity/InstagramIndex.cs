using System;

namespace SC.SocialObserver.BaseLibraries.Domain.Entity
{
    /// <summary>
    /// The class that gathers the properties of the Instagram Indexes.
    /// </summary>
    public class InstagramIndex : BaseCommon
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
        /// The amount of days for the collected data.
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// The Eₐ index.
        /// </summary>
        public decimal Eₐ { get; set; }
        /// <summary>
        /// The TAₐ index.
        /// </summary>
        public decimal TAₐ { get; set; }
        /// <summary>
        /// The TF index.
        /// </summary>
        public decimal TF { get; set; }
        /// <summary>
        /// The TFⁿ index.
        /// </summary>
        public decimal TFⁿ { get; set; }
        /// <summary>
        /// The I index.
        /// </summary>
        public decimal I { get; set; }
        /// <summary>
        /// The iBRᵖ index
        /// </summary>
        public decimal SCSocialObserverᵖ { get; set; }
        /// <summary>
        /// The id of the Instagram Grouped Data that owns this Instagram Index.
        /// </summary>
        public Guid InstagramGroupedDataId { get; set; }
        /// <summary>
        /// The navigation property of the Instagram Grouped Data that owns this Instagram Index.
        /// </summary>
        public virtual InstagramGroupedData InstagramGroupedData { get; set; }
    }
}
