using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace SC.SocialObserver.AuthManager.Domain.Entity
{
    /// <summary>
    /// The class that represents the application's roles while extending the <see cref="IdentityRole{TKey}"/> class.
    /// </summary>
    public class Role : IdentityRole<Guid>
    {
        /// <summary>
        /// The description of the role.
        /// </summary>
        public string Description { get; set; }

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
        /// The navigation property of the roles associations owned by this role.
        /// </summary>
        public virtual List<RoleClaim> RolesClaims { get; set; }
        /// <summary>
        /// The navigation property of the roles associations owned by this role.
        /// </summary>
        public virtual List<UserRole> UsersRoles { get; set; }
    }
}
