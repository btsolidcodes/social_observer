using SC.SocialObserver.BaseLibraries.Data.Internal.Repository;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using SC.SocialObserver.Scraper.Data.Internal.Context;
using SC.SocialObserver.Scraper.Domain.Interface.Repository;
using System;

namespace SC.SocialObserver.Scraper.Data.Internal.Repository
{
    /// <inheritdoc cref="IInstagramProfileDatasetRepository"/>
    public class InstagramProfileDatasetRepository : BaseRepository<InstagramProfileScraperDataset, SCSocialObserverScraperContext>, IInstagramProfileDatasetRepository
    {
        /// <summary>
        /// The <see cref="InstagramProfileDatasetRepository"/>'s constructor.
        /// </summary>
        /// <param name="context">The context class for which this instance is being type-set.</param>
        public InstagramProfileDatasetRepository(Lazy<SCSocialObserverScraperContext> context) : base(context)
        {
        }
    }
}
