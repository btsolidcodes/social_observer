using SC.SocialObserver.Dashboard.Application.Model.User.View;
using SC.SocialObserver.Dashboard.Domain.Entity;

namespace SC.SocialObserver.Dashboard.Application.Model.Admin.View
{
    /// <summary>
    /// The class that gathers the <see cref="InstagramProcessedData"/> visualization properties.
    /// </summary>
    public class InstagramProcessedDataViewModel : CommonViewModel
    {
        /// <summary>
        /// The <see cref="InstagramProcessedDataViewModel"/>'s constructor.
        /// </summary>
        /// <param name="dataModel">The data model <see cref="InstagramProcessedData"/> object that is base for the view model <see cref="InstagramProcessedDataViewModel"/>'s creation.</param>
        public InstagramProcessedDataViewModel(InstagramProcessedData dataModel) : base(dataModel.Id, dataModel.Status, dataModel.Created, dataModel.Modified)
        {
            FullName = dataModel.FullName;
            ProfileName = dataModel.ProfileName;
            InputUrl = dataModel.InputUrl;
            Followers = dataModel.Followers;
            Likes = dataModel.Likes;
            Comments = dataModel.Comments;
            Play = dataModel.Play;
            Posts = dataModel.Posts;
            Timestamp = dataModel.Timestamp.ToString("yyyy-MM-dd");
            Interval = dataModel.Interval;
            Eₐ = dataModel.Eₐ;
            TAₐ = dataModel.TAₐ;
            TF = dataModel.TF;
            TFⁿ = dataModel.TFⁿ;
            I = dataModel.I;
            SCSocialObserverᵖ = dataModel.SCSocialObserverᵖ;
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
        public string Timestamp { get; set; }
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
    }
}
