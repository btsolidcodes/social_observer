using Microsoft.AspNetCore.Identity;
using System;

namespace SC.SocialObserver.AuthManager.Domain.Entity
{
    /// <summary>
    /// The class that represents the application's users' roles while extending the <see cref="IdentityUserToken{TKey}"/> class.
    /// </summary>
    public class UserToken : IdentityUserToken<Guid>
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
        /// The navigation property of the user that owns this token.
        /// </summary>
        public virtual User User { get; set; }
    }
}
