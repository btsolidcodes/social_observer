using SC.SocialObserver.Analytics.Application.Model.User;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;

namespace SC.SocialObserver.Analytics.Application.Model.Admin.View
{
    /// <summary>
    /// The class that gathers the key visualization properties of the <see cref="InstagramProfileScraperDataset"/>
    /// </summary>
    public class InstagramProfileViewModel : CommonViewModel
    {
        /// <summary>
        /// The <see cref="InstagramProfileViewModel"/>'s constructor.
        /// </summary>
        /// <param name="dataModel">The data model <see cref="InstagramProfileScraperDataset"/> object that is base for the view model <see cref="InstagramProfileViewModel"/>'s creation.</param>
        public InstagramProfileViewModel(InstagramProfileScraperDataset dataModel) : base(dataModel.Id, dataModel.Status, dataModel.Created, dataModel.Modified)
        {
            InputUrl = dataModel.InputUrl;
            Url = dataModel.Url;
            UserName = dataModel.UserName;
            FullName = dataModel.FullName;
            Followers = dataModel.FollowersCount.Value;
            Timestamp = dataModel.Timestamp;
        }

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
        public int Followers { get; set; }
        /// <summary>
        /// The date and time when the profile information was collected.
        /// </summary>
        public DateTimeOffset Timestamp { get; set; }
    }
}
