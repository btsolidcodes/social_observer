using System.Collections.Generic;

namespace SC.SocialObserver.Analytics.Application.Model.Admin.Request
{
    /// <summary>
    /// The class that holds the required properties for creating a <see cref="List{T}"/> of Instagram Profile objects.
    /// </summary>
    public class ImportInstagramProfilesRequestModel
    {
        /// <summary>
        /// The user names of the accounts that owns the profiles.
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// The full name of the profiles' account.
        /// </summary>
        public string FullName { get; set; }
        /// <summary>
        /// The status of the profiles' accounts.
        /// </summary>
        public int? Status { get; set; }
    }
}
