using Microsoft.AspNetCore.Identity;
using System;

namespace SC.SocialObserver.AuthManager.Domain.Entity
{
    /// <summary>
    /// The class that represents the application's users' claims while extending the <see cref="IdentityUserClaim{TKey}"/> class.
    /// </summary>
    public class UserClaim : IdentityUserClaim<Guid>
    {
        /// <summary>
        /// The object's global unique identifier.
        /// </summary>
        public new Guid Id { get; set; }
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
        /// The navigation property of the user that owns this claim.
        /// </summary>
        public virtual User User { get; set; }
    }
}
