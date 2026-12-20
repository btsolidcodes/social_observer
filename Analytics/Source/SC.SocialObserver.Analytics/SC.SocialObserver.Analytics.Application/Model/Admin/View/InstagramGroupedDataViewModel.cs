using SC.SocialObserver.Analytics.Application.Model.User;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;

namespace SC.SocialObserver.Analytics.Application.Model.Admin.View
{
    /// <summary>
    /// The class that gathers the visualization properties of the <see cref="InstagramGroupedData"/>
    /// </summary>
    public class InstagramGroupedDataViewModel : CommonViewModel
    {
        /// <summary>
        /// The <see cref="InstagramGroupedDataViewModel"/>'s constructor.
        /// </summary>
        /// <param name="dataModel">The data model <see cref="InstagramGroupedData"/> object that is base for the view model <see cref="InstagramGroupedDataViewModel"/>'s creation.</param>
        public InstagramGroupedDataViewModel(InstagramGroupedData dataModel) : base(dataModel.Id, dataModel.Status, dataModel.Created, dataModel.Modified)
        {
            FullName = dataModel.FullName;
            ProfileName = dataModel.ProfileName;
            InputUrl = dataModel.InputUrl;
            Followers = dataModel.Followers;
            Likes = dataModel.Likes;
            Comments = dataModel.Comments;
            Play = dataModel.Play;
            Posts = dataModel.Posts;
            Timestamp = dataModel.Timestamp;
            Interval = dataModel.Interval;
        }

        /// <summary>
        /// The name of the gov. department.
        /// </summary>
        public string FullName { get; set; }
        /// <summary>
        /// The name of the Instagram Profile.
        /// </summary>
        public string ProfileName { get; set; }
        /// <summary>
        /// The url from which the data was collected.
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
        /// The date and time when the data was collected.
        /// </summary>
        public DateTimeOffset Timestamp { get; set; }
        /// <summary>
        /// The interval that is considered for the collection of date.
        /// </summary>
        public int Interval { get; set; }
    }
}
