using SC.SocialObserver.Analytics.Data.Internal.Context;
using SC.SocialObserver.Analytics.Domain.Interface.Repository;
using SC.SocialObserver.BaseLibraries.Data.Internal.Repository;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;

namespace SC.SocialObserver.Analytics.Data.Internal.Repository
{
    /// <inheritdoc cref="IInstagramGroupedDataRepository"/>
    public class InstagramGroupedDataRepository : BaseRepository<InstagramGroupedData, SCSocialObserverAnalyticsContext>, IInstagramGroupedDataRepository
    {
        /// <summary>
        /// The <see cref="InstagramGroupedDataRepository"/>'s constructor.
        /// </summary>
        /// <param name="context">The context class for which this instance is being type-set.</param>
        public InstagramGroupedDataRepository(Lazy<SCSocialObserverAnalyticsContext> context) : base(context)
        {
        }
    }
}
