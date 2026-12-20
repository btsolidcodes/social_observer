using SC.SocialObserver.BaseLibraries.Domain.Entity;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using SC.SocialObserver.Scraper.Domain.Interface.Context;

namespace SC.SocialObserver.Scraper.Domain.Interface.Repository
{
    /// <summary>
    /// The database access implementation class for objects of type <see cref="CommonScraper"/>.
    /// </summary>
    public interface ICommonScraperRepository : IBaseRepository<CommonScraper, ISCSocialObserverScraperContext>
    {
    }
}
