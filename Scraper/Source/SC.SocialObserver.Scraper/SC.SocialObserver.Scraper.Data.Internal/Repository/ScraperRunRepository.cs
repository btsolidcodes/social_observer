using SC.SocialObserver.BaseLibraries.Data.Internal.Repository;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using SC.SocialObserver.Scraper.Data.Internal.Context;
using SC.SocialObserver.Scraper.Domain.Interface.Repository;
using System;

namespace SC.SocialObserver.Scraper.Data.Internal.Repository
{
    /// <inheritdoc cref="IScraperRunRepository"/>
    public class ScraperRunRepository : BaseRepository<ScraperRun, SCSocialObserverScraperContext>, IScraperRunRepository
    {
        /// <summary>
        /// The <see cref="ScraperRunRepository"/>'s constructor.
        /// </summary>
        /// <param name="context">The context class for which this instance is being type-set.</param>
        public ScraperRunRepository(Lazy<SCSocialObserverScraperContext> context) : base(context)
        {
        }
    }
}
