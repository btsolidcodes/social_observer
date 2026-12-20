using SC.SocialObserver.AuthManager.Data.Internal.Context;
using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Interface.Repository;
using SC.SocialObserver.BaseLibraries.Data.Internal.Repository;
using System;

namespace SC.SocialObserver.AuthManager.Data.Internal.Repository
{
    /// <inheritdoc cref="IClientRepository"/>
    public class ClientRepository : BaseRepository<Client, SCSocialObserverAuthManagerContext>, IClientRepository
    {
        /// <summary>
        /// The <see cref="ClientRepository"/>'s constructor.
        /// </summary>
        /// <param name="context">The context class for which this instance is being type-set.</param>
        public ClientRepository(Lazy<SCSocialObserverAuthManagerContext> context) : base(context)
        {
        }
    }
}
