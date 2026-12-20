using SC.SocialObserver.BaseLibraries.Data.Internal.Repository;
using SC.SocialObserver.Dashboard.Data.Internal.Context;
using SC.SocialObserver.Dashboard.Domain.Entity;
using SC.SocialObserver.Dashboard.Domain.Interface.Repository;
using System;

namespace SC.SocialObserver.Dashboard.Data.Internal.Repository
{
    /// <inheritdoc cref="IInstagramProcessedDataRepository"/>
    public class InstagramProcessedDataRepository : BaseRepository<InstagramProcessedData, SCSocialObserverDashboardContext>, IInstagramProcessedDataRepository
    {
        /// <summary>
        /// The <see cref="InstagramProcessedDataRepository"/>'s constructor.
        /// </summary>
        /// <param name="context">The context class for which this instance is being type-set.</param>
        public InstagramProcessedDataRepository(Lazy<SCSocialObserverDashboardContext> context) : base(context)
        {
        }
    }
}
