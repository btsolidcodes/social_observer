using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Domain.Entity
{
    /// <summary>
    /// The class that represents Instagram scraped data.
    /// </summary>
    public class InstagramScraperDataset : BaseCommon
    {
        /// <summary>
        /// The <see cref="InstagramScraperDataset"/>'s default/empty constructor.
        /// </summary>
        public InstagramScraperDataset()
        {
        }

        /// <summary>
        /// The internal id of the data collected by the scraper.
        /// </summary>
        public string DataId { get; set; }
        /// <summary>
        /// The URL of the object that was collected by the scrapper.
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// The URL of the page that was monitored by the scraper.
        /// </summary>
        public string InputUrl { get; set; }
        /// <summary>
        /// The date and time when the object was posted.
        /// </summary>
        public DateTimeOffset Timestamp { get; set; }
        /// <summary>
        /// The string object that contains the full data of the scraped object.
        /// </summary>
        public string FullObjectData { get; set; }
        /// <summary>
        /// The structured object that contains the full data of the scraped object.
        /// </summary>
        public InstagramFullObject FullObjectStructured
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(FullObjectData))
                    return JObject.Parse(FullObjectData).ToObject<InstagramFullObject>();
                else
                    return null;
            }
            set
            {
                FullObjectStructured = value;
            }
        }

        /// <summary>
        /// The id of the Run that owns this Instagram data.
        /// </summary>
        public Guid RunId { get; set; }
        /// <summary>
        /// The id of the Instagram Profile that owns this Instagram data.
        /// </summary>
        public Guid InstagramProfileId { get; set; }

        /// <summary>
        /// The navigation property of the Scraper Run that owns this Instagram Scraper Dataset.
        /// </summary>
        public virtual ScraperRun Run { get; set; }
        /// <summary>
        /// The navigation property of the Instagram Profile that owns this Instagram data.
        /// </summary>
        public virtual InstagramProfileScraperDataset InstagramProfile { get; set; }
    }

    /// <summary>
    /// The class that gathers the complete data of the Instagram scraper objects.
    /// </summary>
    public class InstagramFullObject
    {
        /// <summary>
        /// The alternative text of the object.
        /// </summary>
        public string Alt { get; set; }
        /// <summary>
        /// The caption of the object.
        /// </summary>
        public string Caption { get; set; }
        /// <summary>
        /// The child objects of this object.
        /// </summary>
        public List<InstagramFullObject> ChildPosts { get; set; }
        /// <summary>
        /// The list of coauthors of the object.
        /// </summary>
        public List<InstagramOwner> CoauthorProducers { get; set; }
        /// <summary>
        /// The amount of comments of the object.
        /// </summary>
        public int? CommentsCount { get; set; }
        /// <summary>
        /// The height dimension of the object.
        /// </summary>
        public int? DimensionsHeight { get; set; }
        /// <summary>
        /// The width dimension of the object.
        /// </summary>
        public int? DimensionsWidth { get; set; }
        /// <summary>
        /// The display URL of the object.
        /// </summary>
        public string DisplayUrl { get; set; }
        /// <summary>
        /// The first comment the object had.
        /// </summary>
        public string FirstComment { get; set; }
        /// <summary>
        /// The APIFY id of the data collected by the scraper.
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// The list of images URL of the object.
        /// </summary>
        public List<string> Images { get; set; }
        /// <summary>
        /// A flag indicating if the object's post was sponsored.
        /// </summary>
        public bool? IsSponsored { get; set; }
        /// <summary>
        /// The hashtags that were used with the object.
        /// </summary>
        public List<string> Hashtags { get; set; }
        /// <summary>
        /// The URL of the page that was monitored by the scraper.
        /// </summary>
        public string InputUrl { get; set; }
        /// <summary>
        /// The amount of likes of the object
        /// </summary>
        public int? LikesCount { get; set; }
        /// <summary>
        /// The latest comments of the object.
        /// </summary>
        public List<InstagramComment> LatestComments { get; set; }
        /// <summary>
        /// The mentions the object had.
        /// </summary>
        public List<string> Mentions { get; set; }
        /// <summary>
        /// The info of the objects music.
        /// </summary>
        public InstagramMusic MusicInfo { get; set; }
        /// <summary>
        /// The full name of the owner of the object.
        /// </summary>
        public string OwnerFullName { get; set; }
        /// <summary>
        /// The id of the owner of the object.
        /// </summary>
        public string OwnerId { get; set; }
        /// <summary>
        /// The user name of the owner of the object.
        /// </summary>
        public string OwnerUserName { get; set; }
        /// <summary>
        /// The type of product of the object.
        /// </summary>
        public string ProductType { get; set; }
        /// <summary>
        /// The short reference code for the object.
        /// </summary>
        public string ShortCode { get; set; }
        /// <summary>
        /// The date and time when the object was posted.
        /// </summary>
        public DateTimeOffset? Timestamp { get; set; }
        /// <summary>
        /// The object's tagged users.
        /// </summary>
        public List<InstagramOwner> TaggedUsers { get; set; }
        /// <summary>
        /// The type of the object.
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// The URL of the object that was collected by the scrapper.
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// The duration of the object's video.
        /// </summary>
        public double? VideoDuration { get; set; }
        /// <summary>
        /// The amount of times the object's video was started.
        /// </summary>
        public int? VideoPlayCount { get; set; }
        /// <summary>
        /// The URL of the video of the object.
        /// </summary>
        public string VideoUrl { get; set; }
        /// <summary>
        /// The amount of the times the object's video was watched.
        /// </summary>
        public int? VideoViewCount { get; set; }
    }

    /// <summary>
    /// The class that holds the properties of a comment.
    /// </summary>
    public class InstagramComment
    {
        /// <summary>
        /// The id of the comment.
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// The amount of likes of the comment.
        /// </summary>
        public int? LikesCount { get; set; }
        /// <summary>
        /// The user name of the owner of the comment.
        /// </summary>
        public string OwnerUserName { get; set; }
        /// <summary>
        /// The URL of the picture of the owner of the comment.
        /// </summary>
        public string OwnerProfilePicUrl { get; set; }
        /// <summary>
        /// The owner of the comment object.
        /// </summary>
        public InstagramOwner Owner { get; set; }
        /// <summary>
        /// The list of replies of the comment.
        /// </summary>
        public List<InstagramComment> Replies { get; set; }
        /// <summary>
        /// The amount of replies of the comment.
        /// </summary>
        public int? RepliesCount { get; set; }
        /// <summary>
        /// The text value of the comment.
        /// </summary>
        public string Text { get; set; }
        /// <summary>
        /// The date and time when the comment was posted.
        /// </summary>
        public DateTimeOffset? Timestamp { get; set; }
    }

    /// <summary>
    /// The class that gathers the properties of the owner of a comment.
    /// </summary>
    public class InstagramOwner
    {
        /// <summary>
        /// The id of the owner.
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// The owner's full name.
        /// </summary>
        [JsonProperty("full_name")]
        public string FullName { get; set; }
        /// <summary>
        /// The flag indicating if the owner is a verified user.
        /// </summary>
        [JsonProperty("is_verified")]
        public bool? IsVerified { get; set; }
        /// <summary>
        /// The URL of the owner's profile picture.
        /// </summary>
        [JsonProperty("profile_pic_url")]
        public string ProfilePicUrl { get; set; }
        /// <summary>
        /// The username of the owner.
        /// </summary>
        public string UserName { get; set; }
    }

    /// <summary>
    /// The class that gathers the properties of the object's music.
    /// </summary>
    public class InstagramMusic
    {
        /// <summary>
        /// The id of the audio.
        /// </summary>
        [JsonProperty("audio_id")]
        public string AudioId { get; set; }
        /// <summary>
        /// The music's artist name.
        /// </summary>
        [JsonProperty("artist_name")]
        public string ArtistName { get; set; }
        /// <summary>
        /// A flag indicating if the music audio should be muted.
        /// </summary>
        [JsonProperty("should_mute_audio")]
        public bool? ShouldMuteAudio { get; set; }
        /// <summary>
        /// The reason for why the audio should be muted.
        /// </summary>
        [JsonProperty("should_mute_audio_reason")]
        public string ShouldMuteAudioReason { get; set; }
        /// <summary>
        /// The name of the music.
        /// </summary>
        [JsonProperty("song_name")]
        public string SongName { get; set; }
        /// <summary>
        /// A flag indicating if the music uses the original audio.
        /// </summary>
        [JsonProperty("uses_original_audio")]
        public bool? UsesOriginalAudio { get; set; }
    }
}
