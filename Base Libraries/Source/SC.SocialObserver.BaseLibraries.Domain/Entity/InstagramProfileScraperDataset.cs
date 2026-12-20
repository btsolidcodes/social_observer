using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Domain.Entity
{
    /// <summary>
    /// The class that represents Instagram Profile scraped data.
    /// </summary>
    public class InstagramProfileScraperDataset : BaseCommon
    {
        /// <summary>
        /// The <see cref="InstagramProfileScraperDataset"/>'s default/empty constructor.
        /// </summary>
        public InstagramProfileScraperDataset() { }

        /// <summary>
        /// The int?ernal id of the data collected by the scraper.
        /// </summary>
        public string DataId { get; set; }
        /// <summary>
        /// The URL of the page that was monitored by the scraper.
        /// </summary>
        public string InputUrl { get; set; }
        /// <summary>
        /// The URL of the object that was collected by the scrapper.
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// The user name of the account that owns the profile.
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// The full name of the profile's account.
        /// </summary>
        public string FullName { get; set; }
        /// <summary>
        /// The amount of followers of the profile.
        /// </summary>
        public int? FollowersCount { get; set; }
        /// <summary>
        /// The flag indicating if the profile account is verified.
        /// </summary>
        public bool? Verified { get; set; }
        /// <summary>
        /// The date and time when the profile information was collected.
        /// </summary>
        public DateTimeOffset Timestamp { get; set; }
        /// <summary>
        /// The string object that contains the full data of the scraped object.
        /// </summary>
        public string FullObjectData { get; set; }
        /// <summary>
        /// The structured object that contains the full data of the scraped object.
        /// </summary>
        public InstagramProfileFullObject FullObjectStructured
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(FullObjectData))
                    return JObject.Parse(FullObjectData).ToObject<InstagramProfileFullObject>();
                else
                    return null;
            }
            set
            {
                FullObjectStructured = value;
            }
        }

        /// <summary>
        /// The id of the Run that owns this Instagram Scraper Dataset.
        /// </summary>
        public Guid RunId { get; set; }

        /// <summary>
        /// The navigation property of the Scraper Run that owns this Instagram Scraper Dataset.
        /// </summary>
        public virtual ScraperRun Run { get; set; }

        /// <summary>
        /// The navigation property of the Instagram Posts that this Instagram Profile owns.
        /// </summary>
        public virtual List<InstagramScraperDataset> InstagramPosts { get; set; }
    }

    /// <summary>
    /// The class that gathers the complete data of the Instagram Profile scraped objects.
    /// </summary>
    public class InstagramProfileFullObject
    {
        /// <summary>
        /// The profile's biography.
        /// </summary>
        public string Biography { get; set; }
        /// <summary>
        /// The name of the business category of the profile.
        /// </summary>
        public string BusinessCategoryName { get; set; }
        /// <summary>
        /// The int?ernal id of the data collected by the scraper.
        /// </summary>
        [JsonProperty("id")]
        public string DataId { get; set; }
        /// <summary>
        /// The value of the single external URL linked to the profile.
        /// </summary>
        public string ExternalUrl { get; set; }
        /// <summary>
        /// The profile's external URLs.
        /// </summary>
        public List<InstagramProfileExternalUrl> ExternalUrls { get; set; }
        /// <summary>
        /// The value of the lynx URL linked to the profile.
        /// </summary>
        public string ExternalUrlShimmed { get; set; }
        /// <summary>
        /// The profile Facebook Id.
        /// </summary>
        public string FbId { get; set; }
        /// <summary>
        /// The amount of followers of the profile.
        /// </summary>
        public int? FollowersCount { get; set; }
        /// <summary>
        /// The number of follows the profile has.
        /// </summary>
        public int? FollowsCount { get; set; }
        /// <summary>
        /// The full name of the profile's account.
        /// </summary>
        public string FullName { get; set; }
        /// <summary>
        /// The flag indicating if the profile owns a channel.
        /// </summary>
        public bool? HasChannel { get; set; }
        /// <summary>
        /// The amount of reel's highlights.
        /// </summary>
        public int? HighlightReelCount { get; set; }
        /// <summary>
        /// The URL of the page that was monitored by the scraper.
        /// </summary>
        public string InputUrl { get; set; }
        /// <summary>
        /// The flag indicating if the profile account is a business account.
        /// </summary>
        public bool? IsBusinessAccount { get; set; }
        /// <summary>
        /// The flag indicating if the owner of the profile has joined Instagram recently.
        /// </summary>
        public bool? JoinedRecently { get; set; }
        /// <summary>
        /// The amount of views of the Instagram TV for this profile.
        /// </summary>
        public int? IgTvVideoCount { get; set; }
        /// <summary>
        /// The flag indicating if the profile is a private profile.
        /// </summary>
        [JsonProperty("private")]
        public bool? IsPrivate { get; set; }
        /// <summary>
        /// The lastest Instagram TV videos of the profile.
        /// </summary>
        public List<InstagramProfileLatestIgTvVideo> LatestIgTvVideos { get; set; }
        /// <summary>
        /// The profile's latest posts.
        /// </summary>
        public List<InstagramProfileLatestPost> LatestPosts { get; set; }
        /// <summary>
        /// The URL of the profile picture.
        /// </summary>
        public string ProfilePicUrl { get; set; }
        /// <summary>
        /// The URL of the profile picture in high-definition.
        /// </summary>
        public string ProfilePicUrlHD { get; set; }
        /// <summary>
        /// The list of profiles that are related to the profile.
        /// </summary>
        public List<InstagramProfileRelatedProfile> RelatedProfiles { get; set; }
        /// <summary>
        /// The URL of the object that was collected by the scrapper.
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// The user name of the account that owns the profile.
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// The flag indicating if the profile is verified.
        /// </summary>
        public bool? Verified { get; set; }
    }

    /// <summary>
    /// The class that gathers the external urls related to a Instagram Profile.
    /// </summary>
    public class InstagramProfileExternalUrl
    {
        /// <summary>
        /// The title of the URL.
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// The Instagram linked URL.
        /// </summary>
        [JsonProperty("lynx_url")]
        public string LynxUrl { get; set; }
        /// <summary>
        /// The URL value.
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// The description of the link type.
        /// </summary>
        public string LinkType { get; set; }
    }

    /// <summary>
    /// The class that gathers the properties of a Instagram Profile Related Profile.
    /// </summary>
    public class InstagramProfileRelatedProfile
    {
        /// <summary>
        /// The int?ernal id of the data collected by the scraper.
        /// </summary>
        [JsonProperty("id")]
        public string DataId { get; set; }
        /// <summary>
        /// The full name of the profile's account.
        /// </summary>
        public string FullName { get; set; }
        /// <summary>
        /// The flag indicating if the profile is a private profile.
        /// </summary>
        [JsonProperty("is_private")]
        public bool? IsPrivate { get; set; }
        /// <summary>
        /// The URL of the profile picture.
        /// </summary>
        [JsonProperty("profile_pic_url")]
        public string ProfilePicUrl { get; set; }
        /// <summary>
        /// The user name of the account that owns the profile.
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// The flag indicating if the profile is verified.
        /// </summary>
        [JsonProperty("is_verified")]
        public bool? Verified { get; set; }
    }

    /// <summary>
    /// The class that gathers the properties of the Latest Instagram TV Video of the profile.
    /// </summary>
    public class InstagramProfileLatestIgTvVideo
    {
        /// <summary>
        /// The alternative text for the video.
        /// </summary>
        public string Alt { get; set; }
        /// <summary>
        /// The caption of the video.
        /// </summary>
        public string Caption { get; set; }
        /// <summary>
        /// The amount of comments of the video.
        /// </summary>
        public int? CommentsCount { get; set; }
        /// <summary>
        /// The flag indicating if the comments are disabled for the video.
        /// </summary>
        public bool? CommentsDisabled { get; set; }
        /// <summary>
        /// The internal id of the video.
        /// </summary>
        [JsonProperty("id")]
        public string DataId { get; set; }
        /// <summary>
        /// The height dimension of the object.
        /// </summary>
        public int? DimensionsHeight { get; set; }
        /// <summary>
        /// The width dimension of the object.
        /// </summary>
        public int? DimensionsWidth { get; set; }
        /// <summary>
        /// The URL of the image that is displayed for the video.
        /// </summary>
        public string DisplayUrl { get; set; }
        /// <summary>
        /// The video's hashtags.
        /// </summary>
        public List<string> HashTags { get; set; }
        /// <summary>
        /// The amount of likes of the video.
        /// </summary>
        public int? LikesCount { get; set; }
        /// <summary>
        /// The video's mentions.
        /// </summary>
        public List<string> Mentions { get; set; }
        /// <summary>
        /// The id of the owner of the video.
        /// </summary>
        public string OwnerId { get; set; }
        /// <summary>
        /// The username of the owner of the video.
        /// </summary>
        public string OwnerUserName { get; set; }
        /// <summary>
        /// The video's product type.
        /// </summary>
        public string ProductType { get; set; }
        /// <summary>
        /// The int?ernal short-code for the video.
        /// </summary>
        public string ShortCode { get; set; }
        /// <summary>
        /// The date and time when the video was posted.
        /// </summary>
        public DateTimeOffset? Timestamp { get; set; }
        /// <summary>
        /// The title of the video.
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// The type of the media.
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// The video's URL.
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// The duration of the video.
        /// </summary>
        public double? VideoDuration { get; set; }
        /// <summary>
        /// The video's URL.
        /// </summary>
        public string VideoUrl { get; set; }
        /// <summary>
        /// The amount of views the video has.
        /// </summary>
        public int? VideoViewCount { get; set; }
    }

    /// <summary>
    /// The class that gathers the properties of the Instagram Profile Latest Post.
    /// </summary>
    public class InstagramProfileLatestPost
    {
        /// <summary>
        /// The alternative text for the post.
        /// </summary>
        public string Alt { get; set; }
        /// <summary>
        /// The post's caption.
        /// </summary>
        public string Caption { get; set; }
        /// <summary>
        /// The post's amount of comments.
        /// </summary>
        public int? CommentsCount { get; set; }
        /// <summary>
        /// The internal id of the post.
        /// </summary>
        [JsonProperty("id")]
        public string DataId { get; set; }
        /// <summary>
        /// The height dimension of the object.
        /// </summary>
        public int? DimensionsHeight { get; set; }
        /// <summary>
        /// The width dimension of the object.
        /// </summary>
        public int? DimensionsWidth { get; set; }
        /// <summary>
        /// The URL of the display image of the post.
        /// </summary>
        public string DisplayUrl { get; set; }
        /// <summary>
        /// The post's hashtags.
        /// </summary>
        public List<string> Hashtags { get; set; }
        /// <summary>
        /// The list of images' URLs of the post.
        /// </summary>
        public List<string> Images { get; set; }
        /// <summary>
        /// The amount of likes of the post.
        /// </summary>
        public int? LikesCount { get; set; }
        /// <summary>
        /// The post's mentions.
        /// </summary>
        public List<string> Mentions { get; set; }
        /// <summary>
        /// The id of the owner of the post.
        /// </summary>
        public string OwnerId { get; set; }
        /// <summary>
        /// The post's owner user name.
        /// </summary>
        public string OnwerUserName { get; set; }
        /// <summary>
        /// The post's product type.
        /// </summary>
        public string ProductType { get; set; }
        /// <summary>
        /// The post's short-code.
        /// </summary>
        public string ShortCode { get; set; }
        /// <summary>
        /// The date and time when the post was posted.
        /// </summary>
        public DateTimeOffset? Timestamp { get; set; }
        /// <summary>
        /// The type of the post.
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// The post's URL.
        /// </summary>
        public string Url { get; set; }
    }
}
