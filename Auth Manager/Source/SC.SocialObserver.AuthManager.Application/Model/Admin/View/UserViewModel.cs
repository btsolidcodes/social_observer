using SC.SocialObserver.AuthManager.Application.Model.User.View;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SC.SocialObserver.AuthManager.Application.Model.Admin.View
{
    /// <summary>
    /// The class that holds the visualization properties for <see cref="User"/> objects.
    /// </summary>
    public class UserViewModel : CommonViewModel
    {
        /// <summary>
        /// The <see cref="UserViewModel"/>'s constructor.
        /// </summary>
        /// <param name="dataModel">The data model <see cref="User"/> object that is base for the view model <see cref="UserViewModel"/>'s creation.</param>
        public UserViewModel(Domain.Entity.User dataModel) : base(dataModel.Id, dataModel.Status, dataModel.Created, dataModel.Modified)
        {
            Email = dataModel.Email;
            UserName = dataModel.UserName;
            DisplayName = dataModel.DisplayName;

            NormalizedUserName = dataModel.NormalizedUserName;
            NormalizedEmail = dataModel.NormalizedEmail;
            EmailConfirmed = dataModel.EmailConfirmed;
            PhoneNumber = dataModel.PhoneNumber;
            PhoneNumberConfirmed = dataModel.PhoneNumberConfirmed;
            TwoFactorEnabled = dataModel.TwoFactorEnabled;
            LockoutEnabled = dataModel.LockoutEnabled;
            LockoutEnd = dataModel.LockoutEnd.HasValue ? dataModel.LockoutEnd.Value.Date : null;

            Application = new(dataModel.Application);

            Claims = dataModel.UsersClaims?.Count > 0 ? dataModel.UsersClaims.Select(x => new ClaimViewModel(x)).ToList() : null;
        }

        /// <summary>
        /// The user's e-mail.
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// The user's username.
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// The user's display name.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// The user's normalized username.
        /// </summary>
        public string NormalizedUserName { get; set; }
        /// <summary>
        /// The user's normalized e-mail.
        /// </summary>
        public string NormalizedEmail { get; set; }
        /// <summary>
        /// The user's flag indicating if their e-mail has been confirmed.
        /// </summary>
        public bool EmailConfirmed { get; set; }
        /// <summary>
        /// The user's phone number
        /// </summary>
        public string PhoneNumber { get; set; }
        /// <summary>
        /// The user's flag indicating if their phone number has been confirmed.
        /// </summary>
        public bool PhoneNumberConfirmed { get; set; }
        /// <summary>
        /// The user's flag indicating if their 02 factor auth process is active.
        /// </summary>
        public bool TwoFactorEnabled { get; set; }
        /// <summary>
        /// The user's flag indicating if they are locked out.
        /// </summary>
        public bool LockoutEnabled { get; set; }
        /// <summary>
        /// The user's date for their lockout to end.
        /// </summary>
        public DateTime? LockoutEnd { get; set; }

        /// <summary>
        /// The navigation property of the application that owns this user.
        /// </summary>
        public ApplicationViewModel Application { get; set; }
        /// <summary>
        /// The navigation property of the claims associations owned by this user.
        /// </summary>
        public List<ClaimViewModel> Claims { get; set; }
    }
}
