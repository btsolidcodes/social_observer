using Microsoft.AspNetCore.Identity;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using System;
using System.Collections.Generic;

namespace SC.SocialObserver.AuthManager.Domain.Entity
{
    /// <summary>
    /// The class that represents the application's users while extending the <see cref="IdentityUser{TKey}"/> class.
    /// </summary>
    public class User : IdentityUser<Guid>
    {
        /// <summary>
        /// The <see cref="User"/>'s default/empty constructor.
        /// </summary>
        public User() { }

        /// <summary>
        /// The <see cref="User"/>'s constructor for creating a <see cref="User"/> object.
        /// </summary>
        /// <param name="email">The user's e-mail.</param>
        /// <param name="phoneNumber">The user's phone number.</param>
        /// <param name="displayName">The user's display name.</param>
        /// <param name="applicationId">The id of the application to which the user belongs to.</param>
        public User(string email, string displayName, string phoneNumber, Guid applicationId)
        {
            Email = email;
            PhoneNumber = phoneNumber;
            UserName = email;

            ApplicationId = applicationId;
            DisplayName = displayName;

            Status = (int)BaseStatus.EnumStatus.Active;
            Created = DateTimeOffset.Now;
        }

        /// <summary>
        /// The <see cref="User"/>'s constructor for editing a <see cref="User"/> object.
        /// </summary>
        /// <param name="id">The id of the user.</param>
        /// <param name="displayName">The user's display name.</param>
        /// <param name="status">The user's status.</param>
        public User(Guid id, string displayName, int status)
        {
            Id = id;
            DisplayName = displayName;
            Status = status;
        }

        /// <summary>
        /// The user's display name.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// The id of the application that owns this user.
        /// </summary>
        public Guid ApplicationId { get; set; }

        /// <summary>
        /// The status of the object.
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// The date and time when the object was created.
        /// </summary>
        public DateTimeOffset Created { get; set; }
        /// <summary>
        /// The date and time when the object was modified.
        /// </summary>
        public DateTimeOffset? Modified { get; set; }
        /// <summary>
        /// The date and time when the object was removed.
        /// </summary>
        public DateTimeOffset? Removed { get; set; }

        /// <summary>
        /// The navigation property of the application that owns this user.
        /// </summary>
        public virtual Application Application { get; set; }

        /// <summary>
        /// The navigation property of the claims associations owned by this user.
        /// </summary>
        public virtual List<UserClaim> UsersClaims { get; set; }
        /// <summary>
        /// The navigation property of the logins associations owned by this user.
        /// </summary>
        public virtual List<UserLogin> UserLogins { get; set; }
        /// <summary>
        /// The navigation property of the roles associations owned by this user.
        /// </summary>
        public virtual List<UserRole> UsersRoles { get; set; }
        /// <summary>
        /// The navigation property of the tokens associations owned by this user.
        /// </summary>
        public virtual List<UserToken> UsersTokens { get; set; }
    }
}
