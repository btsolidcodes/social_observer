using Microsoft.AspNetCore.Identity;
using System;

namespace SC.SocialObserver.AuthManager.Domain.Entity
{
    /// <summary>
    /// The class that represents the application's users' roles while extending the <see cref="IdentityUserRole{TKey}"/> class.
    /// </summary>
    public class UserRole : IdentityUserRole<Guid>
    {
        /// <summary>
        /// The object's global unique identifier.
        /// </summary>
        public Guid Id { get; set; }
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
        /// The navigation property of the role that is owned by the user role association.
        /// </summary>
        public virtual Role Role { get; set; }
        /// <summary>
        /// The navigation property of the user that owns this user role association.
        /// </summary>
        public virtual User User { get; set; }
    }
}
