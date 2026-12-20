using SC.SocialObserver.AuthManager.Data.Internal.Context;
using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Interface.Repository;
using SC.SocialObserver.BaseLibraries.Data.Internal.Repository;
using System;

namespace SC.SocialObserver.AuthManager.Data.Internal.Repository
{
    /// <inheritdoc cref="IUserRepository"/>
    public class UserRepository : BaseRepository<User, SCSocialObserverAuthManagerContext>, IUserRepository
    {
        /// <summary>
        /// The <see cref="UserRepository"/>'s constructor.
        /// </summary>
        /// <param name="context">The context class for which this instance is being type-set.</param>
        public UserRepository(Lazy<SCSocialObserverAuthManagerContext> context) : base(context)
        {
        }
    }
}
